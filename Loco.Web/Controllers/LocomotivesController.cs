
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Loco.Service.Core;
using Loco.Data.Models.Locomotives;

namespace Loco.Web.Controllers
{
    [Authorize]
    public class LocomotivesController:Controller
    {
        private readonly ILocomotiveService _srv;
        public LocomotivesController(ILocomotiveService s){_srv=s;}
        [AllowAnonymous] public async Task<IActionResult> Index(){ var list=await _srv.All(); return View(list); }
        [AllowAnonymous] public async Task<IActionResult> Details(int id){ var e=await _srv.Get(id); if(e==null) return NotFound(); return View(e); }
        public IActionResult Create()=>View(new Locomotive());
        [HttpPost][ValidateAntiForgeryToken] public async Task<IActionResult> Create(Locomotive m,string? editNote){ if(!ModelState.IsValid) return View(m); var email=User.Identity!.Name!; await _srv.Create(m,editNote,email); return RedirectToAction(nameof(Index)); }
        public async Task<IActionResult> Edit(int id){ var e=await _srv.Get(id); if(e==null) return NotFound(); return View(e); }
        [HttpPost][ValidateAntiForgeryToken] public async Task<IActionResult> Edit(int id,Locomotive m,string? editNote){ if(id!=m.Id) return NotFound(); if(!ModelState.IsValid) return View(m); var email=User.Identity!.Name!; await _srv.Edit(m,editNote,email); return RedirectToAction(nameof(Index)); }
        public async Task<IActionResult> Delete(int id){ var e=await _srv.Get(id); if(e==null) return NotFound(); return View(e); }
        [HttpPost,ActionName("Delete")][ValidateAntiForgeryToken] public async Task<IActionResult> DeleteConfirmed(int id){ var email=User.Identity!.Name!; await _srv.Delete(id,email); return RedirectToAction(nameof(Index)); }
    }
}
