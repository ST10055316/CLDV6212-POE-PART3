using Microsoft.AspNetCore.Mvc;
using ABCRetailers.Models;
using ABCRetailers.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System;

namespace ABCRetailers.Controllers
{
    [Authorize] // Add this attribute to protect all actions
    public class UploadController : Controller
    {
        private readonly IFunctionsApi _functionsApi;

        public UploadController(IFunctionsApi functionsApi)
        {
            _functionsApi = functionsApi;
        }

        public ActionResult Index()
        {
            return View(new FileUploadModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(FileUploadModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (model.ProofOfPayment != null && model.ProofOfPayment.Length > 0)
                    {
                        var fileName = await _functionsApi.UploadProofOfPaymentAsync(
                            model.ProofOfPayment,
                            model.OrderId,
                            model.CustomerName
                        );

                        TempData["Success"] = $"File uploaded successfully via API! File name: {fileName}";
                        return View(new FileUploadModel());
                    }
                    else
                    {
                        ModelState.AddModelError("ProofOfPayment", "Please select a file to upload.");
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Error uploading file via API: {ex.Message}");
                }
            }
            return View(model);
        }
    }
}