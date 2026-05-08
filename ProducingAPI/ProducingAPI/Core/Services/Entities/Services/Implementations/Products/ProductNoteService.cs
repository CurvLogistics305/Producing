using ProducingAPI.Core.Domain.DTOs.Product_.ProductNote;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products;
using ProducingAPI.Core.Services.Entities.Interfaces.Products;
using ProducingAPI.Core.Services.Entities.Services.Interfaces;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Products;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products;

namespace ProducingAPI.Core.Services.Entities.Implementations.Products
{
    public class ProductNoteService(
        IProductNoteRepository productNoteRepository,
        IProductService productService,
        INoteService noteService) : IProductNoteService
    {
        private readonly IProductNoteRepository _productNoteRepository = productNoteRepository;
        private readonly IProductService _productService = productService;
        private readonly INoteService _noteService = noteService;

        // Get a specific ProductNote by ProductId and NoteId
        public async Task<GetProductNoteDto> GetProductNoteByIdsAsync(int productId, int noteId)
        {
            var productNote = await _productNoteRepository.GetProductNoteByIdsAsync(productId, noteId);
            return productNote == null
                ? throw new KeyNotFoundException("ProductNote not found")
                : new GetProductNoteDto
                {
                    ProductId = productNote.ProductId,
                    NoteId = productNote.NoteId,
                    ProductName = (await _productService.GetProductByIdAsync(productId)).Name,
                    NoteContent = (await _noteService.GetNoteByIdAsync(noteId)).Content
                };
        }

        // Get all ProductNotes by ProductId
        public async Task<List<GetProductNoteDto>> GetAllProductNotesByProductIdAsync(int productId)
        {
            var productNotes = await _productNoteRepository.GetAllProductNotesByProductIdAsync(productId);
            var product = await _productService.GetProductByIdAsync(productId);

            // Use Task.WhenAll to handle asynchronous calls inside the Select statement
            var productNoteDtos = await Task.WhenAll(productNotes.Select(async pn => new GetProductNoteDto
            {
                ProductId = pn.ProductId,
                NoteId = pn.NoteId,
                ProductName = product.Name,
                NoteContent = (await _noteService.GetNoteByIdAsync(pn.NoteId)).Content
            }));

            return [.. productNoteDtos];
        }

        // Create a new ProductNote
        public async Task CreateProductNoteAsync(CreateProductNoteDto productNoteDto)
        {
            _ = await _productService.GetProductByIdAsync(productNoteDto.ProductId) ??
                throw new KeyNotFoundException("Product not found");

            _ = await _noteService.GetNoteByIdAsync(productNoteDto.NoteId) ??
                throw new KeyNotFoundException("Note not found");

            var productNote = new ProductNote
            {
                ProductId = productNoteDto.ProductId,
                NoteId = productNoteDto.NoteId
            };

            await _productNoteRepository.AddAsync(productNote);
        }

        // Delete a ProductNote by ProductId and NoteId
        public async Task DeleteProductNoteAsync(int productId, int noteId)
        {
            await _productNoteRepository.DeleteAsync(productId, noteId);
        }
    }
}
