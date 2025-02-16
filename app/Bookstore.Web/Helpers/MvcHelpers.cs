using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.SessionState;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Bookstore.Web.Helpers
{
    public static class MvcHelpers
    {
        public static IEnumerable<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> GetSelectListForEnum<T>(this IHtmlHelper html, string emptyItem = null)
            where T : Enum
        {
            if (!string.IsNullOrEmpty(emptyItem))
            {
                yield return new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem()
                {
                    Text = emptyItem
                };
            }
            foreach (var val in Enum.GetValues(typeof(T)))
            {
                yield return new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem()
                {
                    Text = Enum.GetName(typeof(T), val)
                };
            }
        }
    }
}