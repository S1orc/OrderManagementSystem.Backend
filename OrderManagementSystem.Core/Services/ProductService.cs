using AutoMapper;
using OrderManagementSystem.Business.Dtos;
using OrderManagementSystem.Data.Entities;
using OrderManagementSystem.Data.Repositories;
using System.Text.RegularExpressions;

namespace OrderManagementSystem.Business.Services
{
    public interface IProductService
    {
        Task<ProductDto> GetByIdAsync(Guid id);
        Task<ProductDto> GetByCodeAsync(string code);
        Task<IEnumerable<ProductDto>> GetAllAsync();
        Task<ProductDto> CreateAsync(CreateProductDto dto);
        Task<ProductDto> UpdateAsync(Guid id, CreateProductDto dto);
        Task<bool> DeleteAsync(Guid id);
        Task<IEnumerable<ProductDto>> GetByCategoryAsync(string category);
    }

    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ProductService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ProductDto> GetByIdAsync(Guid id)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);
            return _mapper.Map<ProductDto>(product);
        }

        public async Task<ProductDto> GetByCodeAsync(string code)
        {
            var product = await _unitOfWork.Products.GetByCodeAsync(code);
            return _mapper.Map<ProductDto>(product);
        }

        public async Task<IEnumerable<ProductDto>> GetAllAsync()
        {
            var products = await _unitOfWork.Products.GetAllAsync();
            return _mapper.Map<IEnumerable<ProductDto>>(products);
        }

        public async Task<ProductDto> CreateAsync(CreateProductDto dto)
        {
            // Валидация формата кода (XX-XXXX-YYXX)
            if (!Regex.IsMatch(dto.Code, @"^\d{2}-\d{4}-[A-Z]{2}\d{2}$"))
                throw new ArgumentException("Неверный формат кода. Должен быть XX-XXXX-YYXX");

            var existingProduct = await _unitOfWork.Products.GetByCodeAsync(dto.Code);
            if (existingProduct != null)
                throw new InvalidOperationException("Товар с таким кодом уже существует");

            var product = _mapper.Map<Product>(dto);
            await _unitOfWork.Products.AddAsync(product);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<ProductDto>(product);
        }

        public async Task<ProductDto> UpdateAsync(Guid id, CreateProductDto dto)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);
            if (product == null) throw new KeyNotFoundException("Товар не найден");

            if (!Regex.IsMatch(dto.Code, @"^\d{2}-\d{4}-[A-Z]{2}\d{2}$"))
                throw new ArgumentException("Неверный формат кода");

            // Проверка уникальности кода
            if (product.Code != dto.Code)
            {
                var existingProduct = await _unitOfWork.Products.GetByCodeAsync(dto.Code);
                if (existingProduct != null)
                    throw new InvalidOperationException("Код товара уже используется");
            }

            _mapper.Map(dto, product);
            _unitOfWork.Products.Update(product);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<ProductDto>(product);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);
            if (product == null) return false;

            var orderItems = await _unitOfWork.OrderItems.GetByOrderIdAsync(product.Id);
            if (orderItems.Any())
                throw new InvalidOperationException("Невозможно удалить товар, используемый в заказах");

            _unitOfWork.Products.Remove(product);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<IEnumerable<ProductDto>> GetByCategoryAsync(string category)
        {
            var products = await _unitOfWork.Products.GetByCategoryAsync(category);
            return _mapper.Map<IEnumerable<ProductDto>>(products);
        }
    }
}