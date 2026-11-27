(function ($) {
    function clean(s) { return (s || '').replace(/\s+/g, ' ').trim(); }
    $(document).on('blur change', '#inputSearch', function () { this.value = clean(this.value); });
    $(document).on('paste', '#inputSearch', function () { var el = this; setTimeout(function () { el.value = clean(el.value); }, 0); });
    $(document).on('keydown', '#inputSearch', function (e) { if (e.which === 13) this.value = clean(this.value); });
    $(document).on('mousedown', '#btnSearch', function () { var b = document.getElementById('inputSearch'); if (b) b.value = clean(b.value); });
})(jQuery);
