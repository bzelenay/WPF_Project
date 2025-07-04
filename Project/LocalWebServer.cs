using System;
using System.IO;
using System.Net;
using System.Threading.Tasks;

namespace Project.Helpers
{
    public static class MinimalWebServer
    {
        private static HttpListener? _listener;

        public static void Start(string folder, int port = 9696)
        {
            if (_listener != null) return;

            string url = $"http://localhost:{port}/";
            _listener = new HttpListener();
            _listener.Prefixes.Add(url);
            _listener.Start();

            Task.Run(() =>
            {
                while (_listener.IsListening)
                {
                    try
                    {
                        var context = _listener.GetContext();
                        string filename = context.Request.Url!.LocalPath.TrimStart('/');
                        string path = Path.Combine(folder, filename);

                        if (string.IsNullOrEmpty(filename) || !File.Exists(path))
                        {
                            // Default to leaflet.html
                            path = Path.Combine(folder, "leaflet.html");
                        }

                        byte[] content = File.ReadAllBytes(path);
                        context.Response.ContentType = GetContentType(Path.GetExtension(path));
                        context.Response.OutputStream.Write(content, 0, content.Length);
                        context.Response.OutputStream.Close();
                    }
                    catch { /* swallow exceptions on shutdown */ }
                }
            });

            Console.WriteLine($"Serving {folder} on {url}");
        }

        private static string GetContentType(string ext)
        {
            return ext switch
            {
                ".html" => "text/html",
                ".js" => "application/javascript",
                ".css" => "text/css",
                ".png" => "image/png",
                ".jpg" or ".jpeg" => "image/jpeg",
                _ => "application/octet-stream"
            };
        }
    }
}
