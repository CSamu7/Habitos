using Habits.API.Categories.DTO;
using Habits.Models;
using Microsoft.EntityFrameworkCore;

namespace Habits.Services.Categories
{
    public class CategoryService
    {
        private HabitsContext _ctx;
        public CategoryService(HabitsContext ctx)
        {
            _ctx = ctx;
        }
        public async Task<Result<List<Category>>> GetAll(string idUser, CancellationToken ct)
        {
            var categories = await _ctx.Categories
                .AsNoTracking()
                .Where(category => category.IdUser == idUser)
                .ToListAsync(ct);

            return Result<List<Category>>.Success(categories);
        }
        public async Task<Result<Category>> Post(User user, PostCategoryRequest body, CancellationToken ct)
        {
            Category? existentCategory = await _ctx.Categories
                .AsNoTracking()
                .SingleOrDefaultAsync(category => category.Name == body.Name, ct);

            if (existentCategory is not null)
                return Result<Category>.Failure(Status.InvalidData, "Esta categoria ya existe");

            List<Routine> routines = [];

            if (body.Routines.Length > 0)
            {
                routines = body.Routines
                    .Select(idRoutine =>  _ctx.Routines.SingleOrDefault(dbRoutine => dbRoutine.IdRoutine == idRoutine))
                    .OfType<Routine>().ToList() ?? [];
            }

            Category category = new Category { Name = body.Name, Color = new(body.Color), IdUser = user.Id, Routines = routines };
            await _ctx.AddAsync(category, ct);
            await _ctx.SaveChangesAsync(ct);

            return Result<Category>.Success(category);
        }

        /*
        public async Task<Result<Category>> Update()
        {
        }
        */
        public async Task<Result<Category>> Delete(int id, CancellationToken ct)
        {
            Category? existentCategory = await _ctx.Categories.AsNoTracking().SingleOrDefaultAsync(category => category.IdCategory == id, ct);

            if (existentCategory is null) return Result<Category>.Failure(Status.InvalidData, "No se encontro la categoría");

            existentCategory.IsActive = false;

            return Result<Category>.Success();
        }
    }
}
