using System;
using System.Web.Mvc;
using Sentry;

public class SentryExceptionFilter : IExceptionFilter { public void OnException(ExceptionContext filterContext) { if (filterContext.Exception != null && !filterContext.ExceptionHandled) { SentrySdk.CaptureException(filterContext.Exception); } } }

public class FilterConfig { public static void RegisterGlobalFilters(GlobalFilterCollection filters) { filters.Add(new HandleErrorAttribute()); filters.Add(new SentryExceptionFilter()); } }