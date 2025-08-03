using GestionProductos.Web.ProductoService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace GestionProductos.Web.Controllers
{
    public class ProductoController : Controller
    {
        // GET: Producto
        public ActionResult Index()
        {
            return View();
        }

        public JsonResult Listar()
        {
            var client = new ProductoService.ProductoServiceClient();
            var productos = client.Listar();
            return Json(productos, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public void Insertar(Producto producto)
        {
            var client = new ProductoService.ProductoServiceClient();
            client.Insertar(producto);
        }

    }
}