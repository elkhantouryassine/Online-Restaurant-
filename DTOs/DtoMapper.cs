using RestautAppFinal.Models;

namespace RestautAppFinal.DTOs
{
    public static class DtoMapper
    {
        // --- User Mapping ---
        public static UserDto ToDto(this User user)
        {
            if (user == null) return null;

            return new UserDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                Role = user.Role, 
                IsEmployee = user.Isemployee,
                PhoneNum = user.PhoneNum
            };
        }

        // --- Role Mapping ---
        public static RoleDto ToDto(this Role role)
        {
            if (role == null) return null;
            return new RoleDto { Name = role.Name };
        }

        // --- Task Mapping ---
        public static TaskDto ToDto(this Models.Task task)
        {
            if (task == null) return null;

            return new TaskDto
            {
                StartDate = task.StartDate,
                EndDate = task.EndDate,
                Description = task.Description,
                UserId = task.UserId,
                State = task.State
            };
        }

        // --- Table Mapping ---
        public static TableDto ToDto(this Table table)
        {
            if (table == null) return null;

            return new TableDto
            {
                TableNum = table.TableNum,
                IsAvailable = table.Isavailable,
                clientId = table.UserId
            };
        }

        // --- Dish Mapping ---
        public static DishDto ToDto(this Dish dish)
        {
            if (dish == null) return null;

            return new DishDto
            {
                Name = dish.Name,
                Description = dish.Description,
                Price = dish.Price,
                IsPromotion = dish.Ispromotion,
                Image = dish.Image,
             
            };
        }
        

        // --- Stock Mapping ---
        public static StockDto ToDto(this Stock stock)
        {
            if (stock == null) return null;

            return new StockDto
            {
                Product = stock.Product,
                Description = stock.Description,
                Quantity = stock.Quantity,
                Image = stock.Image,
                Price = stock.Price,
            };
        }

        
        public static OrderDto ToDto(this Order order)
        {
            if (order == null) return null;

            return new OrderDto
            {
                Id = order.Id,
                Date = order.Date,
                IsTakeaway = order.Istakeaway,
                Price = order.Price,
                DishName = order.DishName,
                UserId = order.UserId,
                UserName = order.User?.Username ?? "Inconnu"
            };
        }

        
        public static DishProductDto ToDto(this DishProduct dishProduct)
        {
            if (dishProduct == null) return null;

            return new DishProductDto
            {
                DishName = dishProduct.DishName,
                ProductName = dishProduct.StockProduct, 
                QuantityUsed = dishProduct.QuantityUsed
            };
        }
    }
}
