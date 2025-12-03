using FoodSearchApi.Data;
using FoodSearchApi.ElasticClients;
using FoodSearchApi.Models;
using FoodSearchApi.Services;
using FoodSearchApi.Services.Filters;
using FoodSearchApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);
var elasticUrl = builder.Configuration["Elasticsearch:Url"];
var menuItemIndex = builder.Configuration["Elasticsearch:MenuItemIndex"];
var restaurantIndex = builder.Configuration["Elasticsearch:RestaurantIndex"];
builder.Services.AddSingleton(new MenuItemElasticClient(elasticUrl, menuItemIndex));
builder.Services.AddSingleton(new RestaurantElasticClient(elasticUrl, restaurantIndex));

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("PostgreSql"))
);

builder.Services.AddScoped(typeof(IFilter<MenuItemWithRestaurantInfo>), typeof(FuzzySearchFilter<MenuItemWithRestaurantInfo>));
builder.Services.AddScoped(typeof(IFilter<Restaurant>), typeof(FuzzySearchFilter<Restaurant>));

builder.Services.AddScoped(typeof(IFilter<MenuItemWithRestaurantInfo>), typeof(DeliveryFeeFilter<MenuItemWithRestaurantInfo>));
builder.Services.AddScoped(typeof(IFilter<Restaurant>), typeof(DeliveryFeeFilter<Restaurant>));

builder.Services.AddScoped(typeof(IFilter<MenuItemWithRestaurantInfo>), typeof(LocationFilter<MenuItemWithRestaurantInfo>));
builder.Services.AddScoped(typeof(IFilter<Restaurant>), typeof(LocationFilter<Restaurant>));

builder.Services.AddScoped(typeof(IFilter<MenuItemWithRestaurantInfo>), typeof(PriceFilter<MenuItemWithRestaurantInfo>));
builder.Services.AddScoped(typeof(IFilter<Restaurant>), typeof(PriceFilter<Restaurant>));

builder.Services.AddScoped(typeof(IFilter<MenuItemWithRestaurantInfo>), typeof(RatingFilter<MenuItemWithRestaurantInfo>));
builder.Services.AddScoped(typeof(IFilter<Restaurant>), typeof(RatingFilter<Restaurant>));

builder.Services.AddScoped(typeof(IFilter<MenuItemWithRestaurantInfo>), typeof(RestaurantIdFilter<MenuItemWithRestaurantInfo>));
builder.Services.AddScoped(typeof(IFilter<Restaurant>), typeof(RestaurantIdFilter<Restaurant>));
builder.Services.AddScoped<ISearchService<MenuItemWithRestaurantInfo>, MenuItemSearchService>();
builder.Services.AddScoped<ISearchService<Restaurant>, RestaurantSearchService>();
builder.Services.AddScoped<SearchManager>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
