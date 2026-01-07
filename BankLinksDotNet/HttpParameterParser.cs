using System;
using System.Collections.Specialized;
using System.IO;
using System.Net;
using System.Text;
using System.Web;
using Microsoft.AspNetCore.Http;

namespace BanklinksDotNet
{
    public class HttpParameterParser
    {
        private static byte[] GetRequestBytes(Microsoft.AspNetCore.Http.HttpRequest request)
        {
            request.Body.Position = 0;
            using var memoryStream = new MemoryStream();
            request.Body.CopyTo(memoryStream);
            request.Body.Position = 0;
            return memoryStream.ToArray();
        }

        public virtual NameValueCollection GetRequestParameters(Microsoft.AspNetCore.Http.HttpRequest request, string encodingString)
        {
            Encoding encoding = Encoding.GetEncoding(encodingString);

            string queryString = request.Method == WebRequestMethods.Http.Post
                ? encoding.GetString(GetRequestBytes(request))
                : request.QueryString.ToString();

            return HttpUtility.ParseQueryString(queryString, encoding);
        }
    }
}
