using Sentry;
using System;
using System.Net;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace C8.TradeLicense
{
    public class MvcApplication : System.Web.HttpApplication
    {
        private IDisposable _sentry;

        protected void Application_Start()
        {

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            // Initialize Sentry to capture AppDomain unhandled exceptions and more.

            _sentry = SentrySdk.Init(o =>
            {

                //prod

                o.Dsn = "YOUR_SENTRY_DSN";

                //test

                // o.Dsn = "YOUR_SENTRY_DSN";

                // When configuring for the first time, to see what the SDK is doing:

                o.Debug = true;

                // If you are using EF (and installed the NuGet package):

                o.AddEntityFramework();
            });

            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }

        protected void Application_Error()
        {
            Exception exception = Server.GetLastError();

            System.Diagnostics.Trace.TraceError("Application_Error reached. Exception: " +
                (exception == null ? "NULL" : exception.ToString())
            );

            if (exception == null)
                return;

            try
            {
                bool isAntiForgeryIdentityError = exception.Message.Contains("The provided anti-forgery token was meant for a different claims-based user than the current user.");
                bool isMissingAntiForgeryToken = exception.Message.Contains("The required anti-forgery form field \"__RequestVerificationToken\" is not present.");

                // Capture unexpected exceptions, but avoid reporting
                // these two known anti-forgery cases.

                if (!isAntiForgeryIdentityError && !isMissingAntiForgeryToken)
                {
                    SentrySdk.CaptureException(exception);
                }
            }
            catch (Exception sentryException)
            {
                // Log locally if required. Never let Sentry failure
                // prevent the application from handling the error.

                System.Diagnostics.Trace.TraceError("Failed to capture exception in Sentry: " + sentryException);
            }

            // Preserve the existing error-page behavior.

            if (exception.Message.Contains("The provided anti-forgery token was meant for a different claims-based user than the current user."))
            {
                Server.ClearError();
                Response.Redirect("~/ErrorPage/Loginerror", false);
                Context.ApplicationInstance.CompleteRequest();
            }

            else if (exception.Message.Contains( "The required anti-forgery form field \"__RequestVerificationToken\" is not present."))
            {
                Server.ClearError();
                Response.Redirect("~/Home/Index", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            else
            {
                Server.ClearError();
                Response.Redirect("~/ErrorPage/Error", false);
                Context.ApplicationInstance.CompleteRequest();
            }
        }

        protected void Application_End()
        {
            // Flushes out events before shutting down.
            _sentry?.Dispose();
        }
    }
}