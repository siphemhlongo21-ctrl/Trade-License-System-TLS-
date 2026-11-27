using QRCoder;
using QRCoder.Exceptions;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

namespace C8.TradeLicense.Helpers
{
    /// <summary>
    /// Builds the license QR image used by the printed license PDF.
    /// The encoded text is the license number only, with the municipal mark drawn in the centre.
    /// </summary>
    public static class LicenseQrCodeBuilder
    {
        /// <summary>
        /// Navy plate behind the mark. The artwork is white lettering, so it needs this colour to stay readable.
        /// Matches the background of Content/themes/base/images/eThekwiniLogo.png.
        /// </summary>
        private static readonly Color MunicipalNavy = Color.FromArgb(4, 7, 104);

        /// <summary>
        /// Version 5 has enough modules that a centre logo can sit on top and the code still scans.
        /// A short license number would otherwise become a tiny code and the logo would cover too much of it.
        /// </summary>
        private const int PreferredQrVersion = 5;

        /// <summary>
        /// Pixels per QR module. The printed size is set by the licence template; this keeps the image sharp.
        /// </summary>
        private const int PixelsPerModule = 10;

        /// <summary>
        /// Corner curve stays inside the quiet zone so the three finder squares are not clipped.
        /// </summary>
        private const int QuietZoneModules = 4;

        /// <summary>
        /// Writes a PNG whose scan result is the license number, and returns the file path Rotativa can print.
        /// </summary>
        public static string SaveForPdf(int licenseId, string licenseNumber, string outputDirectoryPath, string logoFilePath)
        {
            if (licenseId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(licenseId), "A license id is required to name the QR image.");
            }

            if (string.IsNullOrWhiteSpace(outputDirectoryPath))
            {
                throw new ArgumentException("An output directory is required to save the QR image.", nameof(outputDirectoryPath));
            }

            Directory.CreateDirectory(outputDirectoryPath);

            string licenseQrCodePath = Path.Combine(outputDirectoryPath, licenseId + ".png");
            File.WriteAllBytes(licenseQrCodePath, CreatePngBytes(licenseNumber, logoFilePath));
            return licenseQrCodePath;
        }

        /// <summary>
        /// Creates the PNG bytes for a QR code that contains only the license number and the municipal logo in the centre.
        /// </summary>
        public static byte[] CreatePngBytes(string licenseNumber, string logoFilePath)
        {
            if (string.IsNullOrWhiteSpace(licenseNumber))
            {
                throw new ArgumentException("A license number is required to build the QR code.", nameof(licenseNumber));
            }

            if (string.IsNullOrWhiteSpace(logoFilePath) || !File.Exists(logoFilePath))
            {
                throw new ArgumentException("The eThekwini logo file is required to build the QR code.", nameof(logoFilePath));
            }

            string licenseNumberForQrCode = licenseNumber.Trim();

            using (QRCodeGenerator qrCodeGenerator = new QRCodeGenerator())
            using (QRCodeData qrCodeData = CreateQrCodeData(qrCodeGenerator, licenseNumberForQrCode))
            using (QRCode qrCode = new QRCode(qrCodeData))
            using (Bitmap centerLogo = CreateCenterLogo(logoFilePath))
            using (Bitmap qrCodeImage = qrCode.GetGraphic(
                PixelsPerModule,
                Color.Black,
                Color.White,
                centerLogo,
                24,
                8,
                true,
                Color.White))
            {
                RoundFinderPatterns(qrCodeImage);

                using (Bitmap roundedQrCode = RoundOuterCorners(qrCodeImage, PixelsPerModule * QuietZoneModules))
                using (MemoryStream pngStream = new MemoryStream())
                {
                    roundedQrCode.Save(pngStream, ImageFormat.Png);
                    return pngStream.ToArray();
                }
            }
        }

        /// <summary>
        /// Redraws the three corner finder squares with curved edges. The pattern stays in place so the code can still scan.
        /// </summary>
        private static void RoundFinderPatterns(Bitmap qrCodeImage)
        {
            if (qrCodeImage.Width % PixelsPerModule != 0)
            {
                return;
            }

            int totalModules = qrCodeImage.Width / PixelsPerModule;
            int finderOrigin = QuietZoneModules * PixelsPerModule;
            int farFinderOrigin = (totalModules - QuietZoneModules - 7) * PixelsPerModule;

            using (Graphics graphics = Graphics.FromImage(qrCodeImage))
            {
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                DrawRoundedFinder(graphics, finderOrigin, finderOrigin);
                DrawRoundedFinder(graphics, farFinderOrigin, finderOrigin);
                DrawRoundedFinder(graphics, finderOrigin, farFinderOrigin);
            }
        }

        /// <summary>
        /// Paints one finder: a rounded black ring, a rounded white ring, and a rounded black centre.
        /// </summary>
        private static void DrawRoundedFinder(Graphics graphics, int originX, int originY)
        {
            int finderSize = PixelsPerModule * 7;
            int cornerRadius = PixelsPerModule * 2;

            using (SolidBrush blackBrush = new SolidBrush(Color.Black))
            using (SolidBrush whiteBrush = new SolidBrush(Color.White))
            using (GraphicsPath outerPath = CreateRoundedRectanglePath(new Rectangle(originX, originY, finderSize - 1, finderSize - 1), cornerRadius))
            using (GraphicsPath middlePath = CreateRoundedRectanglePath(
                new Rectangle(originX + PixelsPerModule, originY + PixelsPerModule, finderSize - (PixelsPerModule * 2) - 1, finderSize - (PixelsPerModule * 2) - 1),
                Math.Max(4, cornerRadius - PixelsPerModule)))
            using (GraphicsPath innerPath = CreateRoundedRectanglePath(
                new Rectangle(originX + (PixelsPerModule * 2), originY + (PixelsPerModule * 2), finderSize - (PixelsPerModule * 4) - 1, finderSize - (PixelsPerModule * 4) - 1),
                Math.Max(3, cornerRadius / 2)))
            {
                graphics.FillRectangle(whiteBrush, originX, originY, finderSize, finderSize);
                graphics.FillPath(blackBrush, outerPath);
                graphics.FillPath(whiteBrush, middlePath);
                graphics.FillPath(blackBrush, innerPath);
            }
        }

        /// <summary>
        /// Clips the square QR image to a rounded rectangle. The curve sits in the white quiet zone.
        /// </summary>
        private static Bitmap RoundOuterCorners(Bitmap source, int cornerRadius)
        {
            Bitmap rounded = new Bitmap(source.Width, source.Height, PixelFormat.Format32bppArgb);

            using (Graphics graphics = Graphics.FromImage(rounded))
            using (GraphicsPath roundedPath = CreateRoundedRectanglePath(new Rectangle(0, 0, source.Width - 1, source.Height - 1), cornerRadius))
            using (TextureBrush sourceBrush = new TextureBrush(source))
            {
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                graphics.Clear(Color.White);
                graphics.FillPath(sourceBrush, roundedPath);
            }

            return rounded;
        }

        /// <summary>
        /// Builds a closed rounded rectangle. Callers dispose the path.
        /// </summary>
        private static GraphicsPath CreateRoundedRectanglePath(Rectangle bounds, int cornerRadius)
        {
            int diameter = cornerRadius * 2;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }

        /// <summary>
        /// Builds the QR payload at high error correction so the centre logo can cover part of the pattern.
        /// Falls back to an automatic version when the license number is longer than version 5 can hold.
        /// </summary>
        private static QRCodeData CreateQrCodeData(QRCodeGenerator qrCodeGenerator, string licenseNumberForQrCode)
        {
            try
            {
                return qrCodeGenerator.CreateQrCode(
                    licenseNumberForQrCode,
                    QRCodeGenerator.ECCLevel.H,
                    false,
                    false,
                    QRCodeGenerator.EciMode.Default,
                    PreferredQrVersion);
            }
            catch (DataTooLongException)
            {
                return qrCodeGenerator.CreateQrCode(
                    licenseNumberForQrCode,
                    QRCodeGenerator.ECCLevel.H);
            }
        }

        /// <summary>
        /// Draws the municipal mark on a navy plate with rounded corners so the white lettering stays visible in the QR centre.
        /// </summary>
        private static Bitmap CreateCenterLogo(string logoFilePath)
        {
            const int plateSize = 400;
            const int padding = 28;
            const int cornerRadius = 72;

            Bitmap plate = new Bitmap(plateSize, plateSize, PixelFormat.Format32bppArgb);

            using (Graphics graphics = Graphics.FromImage(plate))
            using (Bitmap sourceLogo = new Bitmap(logoFilePath))
            using (GraphicsPath platePath = CreateRoundedRectanglePath(new Rectangle(0, 0, plateSize - 1, plateSize - 1), cornerRadius))
            using (SolidBrush navyBrush = new SolidBrush(MunicipalNavy))
            {
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                graphics.Clear(Color.Transparent);
                graphics.FillPath(navyBrush, platePath);
                graphics.SetClip(platePath);

                int innerSize = plateSize - (padding * 2);
                float scale = Math.Min(
                    (float)innerSize / sourceLogo.Width,
                    (float)innerSize / sourceLogo.Height);
                int drawWidth = (int)(sourceLogo.Width * scale);
                int drawHeight = (int)(sourceLogo.Height * scale);
                int drawX = (plateSize - drawWidth) / 2;
                int drawY = (plateSize - drawHeight) / 2;

                graphics.DrawImage(sourceLogo, new Rectangle(drawX, drawY, drawWidth, drawHeight));
            }

            return plate;
        }
    }
}
