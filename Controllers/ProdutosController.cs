using Mercadinho.Data;
using Mercadinho.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Mercadinho.Controllers;

public class ProdutosController : Controller
{
    private readonly AppDbContext _context;

    public ProdutosController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var produtos = _context.Produtos.Include(p => p.Categoria).Include(p => p.Fornecedor).ToList();
        return View(produtos);
    }


    public IActionResult Create()
    {
        ViewBag.Categorias = _context.Categorias.ToList();
        ViewBag.Fornecedores = _context.Fornecedores.ToList();
        return View();
    }

    [HttpPost]
    public IActionResult Create(Produto produto)
    {
        if (ModelState.IsValid)
        {
            _context.Produtos.Add(produto);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        return View(produto);
    }
    public IActionResult Edit(int id)
    {
        var produto = _context.Produtos.Find(id);

        ViewBag.Categorias = _context.Categorias.ToList();
        ViewBag.Fornecedores = _context.Fornecedores.ToList();

        return View(produto);
    }

    [HttpPost]
    public IActionResult Edit(Produto produto)
    {
        if (ModelState.IsValid)
        {
            _context.Produtos.Update(produto);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        ViewBag.Categorias = _context.Categorias.ToList();
        ViewBag.Fornecedores = _context.Fornecedores.ToList();

        return View(produto);
    }

    public IActionResult Delete(int id)
    {
        var produto = _context.Produtos.Find(id);
        return View(produto);
    }

    [HttpPost, ActionName("Delete")]
    public IActionResult DeleteConfirm(int id)
    {
        var produto = _context.Produtos.Find(id);
        _context.Produtos.Remove(produto);
        _context.SaveChanges();
        return RedirectToAction("Index");
    }

}
