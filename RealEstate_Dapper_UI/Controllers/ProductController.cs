using RealEstate_Dapper_UI.Dtos.ProductDtos;
using RealEstate_Dapper_UI.Dtos;
using RealEstate_Dapper_UI.Services;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RealEstate_Dapper_UI.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    public class ProductController : Controller
    {
        private readonly IApiService _apiService;

        public ProductController(IApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IActionResult> Index(int page = 1)
        {   
            if (page < 1) return RedirectToAction("Index", new { page = 1 });

            try
            {
                var values = await _apiService.GetAsync<PagedResult<ResultProductDto>>($"Products?page={page}&pageSize=10");
                
                if (values != null && page > values.TotalPages && values.TotalPages > 0)
                {
                    return RedirectToAction("Index", new { page = values.TotalPages });
                }

                return View(values ?? new PagedResult<ResultProductDto>());
            }
            catch (Exception)
            {
                // API'ye bağlanılamadığında sayfa yine de açılsın
            }
            return View(new PagedResult<ResultProductDto>());
        }

        [HttpGet]
        public async Task<IActionResult> CreateProduct()
        {
            var values = await _apiService.GetAsync<List<RealEstate_Dapper_UI.Dtos.CategoryDtos.ResultCategoryDto>>("Categories");
            if (values != null)
            {
                Microsoft.AspNetCore.Mvc.Rendering.SelectList categoryValues = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(values, "CategoryID", "CategoryName");
                ViewBag.v = categoryValues;
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct(CreateProductDto createProductDtos)
        {
            if (!ModelState.IsValid) return View(createProductDtos);
            
            var isSuccess = await _apiService.PostAsync("Products", createProductDtos);
            if (isSuccess)
            {
                TempData["success"] = "İlan başarıyla eklendi.";
                return RedirectToAction("Index");
            }
            TempData["error"] = "İlan eklenirken bir hata oluştu. Lütfen alanları kontrol ediniz.";
            return View(createProductDtos);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            try
            {
                var isSuccess = await _apiService.DeleteAsync($"Products/{id}");
                if (isSuccess)
                {
                    TempData["success"] = "İlan başarıyla silindi.";
                }
                else
                {
                    TempData["error"] = "İlan silinemedi. Lütfen tekrar deneyiniz.";
                }
            }
            catch (Exception ex)
            {
                TempData["error"] = "Silme işlemi sırasında hata oluştu: " + ex.Message;
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateProduct(int id)
        {
            // Kategorileri Çek
            var categoryValues = await _apiService.GetAsync<List<RealEstate_Dapper_UI.Dtos.CategoryDtos.ResultCategoryDto>>("Categories");
            if (categoryValues != null)
            {
                Microsoft.AspNetCore.Mvc.Rendering.SelectList categoryList = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(categoryValues, "CategoryID", "CategoryName");
                ViewBag.v = categoryList;
            }

            var values = await _apiService.GetAsync<UpdateProductDto>($"Products/{id}");
            if (values != null)
            {
                return View(values);
            }
            TempData["error"] = "İlan detayları alınamadı.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> UpdateProduct(UpdateProductDto updateProductDtos)
        {
            if (!ModelState.IsValid)
            {
                var categoryValues = await _apiService.GetAsync<List<RealEstate_Dapper_UI.Dtos.CategoryDtos.ResultCategoryDto>>("Categories");
                if (categoryValues != null)
                {
                    Microsoft.AspNetCore.Mvc.Rendering.SelectList categoryList = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(categoryValues, "CategoryID", "CategoryName");
                    ViewBag.v = categoryList;
                }
                return View(updateProductDtos);
            }
            
            var isSuccess = await _apiService.PutAsync("Products", updateProductDtos);
            if (isSuccess)
            {
                TempData["success"] = "İlan başarıyla güncellendi.";
                return RedirectToAction("Index");
            }
            
            TempData["error"] = "İlan güncellenirken bir hata oluştu.";
            var categoryValues2 = await _apiService.GetAsync<List<RealEstate_Dapper_UI.Dtos.CategoryDtos.ResultCategoryDto>>("Categories");
            if (categoryValues2 != null)
            {
                Microsoft.AspNetCore.Mvc.Rendering.SelectList categoryList = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(categoryValues2, "CategoryID", "CategoryName");
                ViewBag.v = categoryList;
            }
            return View(updateProductDtos);
        }
    }
}


