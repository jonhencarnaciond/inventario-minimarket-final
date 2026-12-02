using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace PracticaTests.Reporting
{
    public static class HtmlReportWriter
    {
        public static string Escribir(List<ScenarioResult> resultados, string carpeta)
        {
            int total = resultados.Count;
            int aprobadas = resultados.Count(r => r.Passed);
            int falladas = total - aprobadas;
            var html = new StringBuilder();

            html.AppendLine("<!DOCTYPE html><html lang='es'><head><meta charset='utf-8'>");
            html.AppendLine("<title>Reporte de pruebas - Inventario Minimarket</title><style>");
            html.AppendLine("body{font-family:'Segoe UI',Arial,sans-serif;margin:0;background:#f3f4f6;color:#1f2937}");
            html.AppendLine("header{background:#1f3a5f;color:#fff;padding:24px 40px}");
            html.AppendLine("main{padding:24px 40px}");
            html.AppendLine(".resumen{display:flex;gap:16px;margin-bottom:24px}");
            html.AppendLine(".tarjeta{background:#fff;border-radius:8px;padding:16px 28px;box-shadow:0 1px 3px rgba(0,0,0,.15)}");
            html.AppendLine(".tarjeta b{display:block;font-size:28px}");
            html.AppendLine("h2{color:#1f3a5f;margin-top:32px}");
            html.AppendLine(".caso{background:#fff;border-radius:8px;padding:16px;margin-bottom:12px;box-shadow:0 1px 3px rgba(0,0,0,.15);display:flex;gap:16px}");
            html.AppendLine(".caso img{width:280px;border:1px solid #d1d5db;border-radius:4px}");
            html.AppendLine(".ok{color:#059669;font-weight:bold}.fallo{color:#dc2626;font-weight:bold}");
            html.AppendLine("pre{white-space:pre-wrap;margin:0}");
            html.AppendLine("</style></head><body>");

            html.AppendLine("<header><h1>Reporte de pruebas automatizadas</h1>");
            html.AppendLine($"<p>Aplicación: Inventario Minimarket · Herramienta: Selenium WebDriver (C#) · Fecha: {DateTime.Now:dd/MM/yyyy HH:mm}</p></header>");
            html.AppendLine("<main>");
            html.AppendLine("<div class='resumen'>");
            html.AppendLine($"<div class='tarjeta'><b>{total}</b>Escenarios</div>");
            html.AppendLine($"<div class='tarjeta'><b class='ok'>{aprobadas}</b>Aprobados</div>");
            html.AppendLine($"<div class='tarjeta'><b class='fallo'>{falladas}</b>Fallidos</div>");
            html.AppendLine("</div>");

            foreach (var grupo in resultados.GroupBy(r => r.UserStory))
            {
                html.AppendLine($"<h2>{WebUtility.HtmlEncode(grupo.Key)}</h2>");
                foreach (var r in grupo)
                {
                    string estado = r.Passed ? "<span class='ok'>APROBADO</span>" : "<span class='fallo'>FALLIDO</span>";
                    html.AppendLine("<div class='caso'><div style='flex:1'>");
                    html.AppendLine($"<h3>{WebUtility.HtmlEncode(r.Scenario)} — {estado}</h3>");
                    html.AppendLine($"<pre>{WebUtility.HtmlEncode(r.Message)}</pre>");
                    html.AppendLine($"<p><small>{r.Time:HH:mm:ss} · {r.DurationSeconds:0.0} s</small></p></div>");
                    if (!string.IsNullOrEmpty(r.Screenshot))
                        html.AppendLine($"<a href='{r.Screenshot}' target='_blank'><img src='{r.Screenshot}' alt='Captura'></a>");
                    html.AppendLine("</div>");
                }
            }

            html.AppendLine("</main></body></html>");

            string ruta = Path.Combine(carpeta, "reporte.html");
            File.WriteAllText(ruta, html.ToString(), Encoding.UTF8);
            return ruta;
        }
    }
}
