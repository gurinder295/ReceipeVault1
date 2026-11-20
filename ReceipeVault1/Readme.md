# Recipe Vault – ASP.NET Core MVC Application

## Project Overview

Recipe Vault is a web application developed using ASP.NET Core MVC and C#. It allows users to manage recipes and their associated ingredients through a simple and user-friendly interface.

This project was developed for **COMP2084 – Server-Side Scripting, Assignment 2** at Georgian College.

The application uses Entity Framework Core and Microsoft SQL Server to store and manage recipe information.

## Technologies Used

- ASP.NET Core MVC (.NET 9)
- C#
- Microsoft SQL Server
- Entity Framework Core
- Razor Views
- HTML5 and CSS3
- Bootstrap
- ASP.NET Core Identity
- Visual Studio 2022
- Git and GitHub

## Features

### Recipe Management

Users can perform CRUD operations on recipes:

- **Create:** Add new recipes with a name, description, cooking time, and instructions.
- **Read:** View a list of saved recipes and their details.
- **Update:** Edit existing recipe information.
- **Delete:** Remove recipes from the database.

### Ingredient Management

The application also supports CRUD operations for ingredients.

Each ingredient contains:

- Ingredient name
- Quantity
- Measurement unit
- Associated recipe

Users can select the recipe associated with each ingredient when creating or editing an ingredient.

### Recipe and Ingredient Relationship

Recipe Vault uses a one-to-many database relationship.

One recipe can contain multiple ingredients, while each ingredient belongs to one recipe.

Entity Framework Core manages this relationship using the `RecipeId` foreign key.

The Recipe Details page displays the ingredients associated with the selected recipe.

### Additional Features

- Responsive navigation and layout using Bootstrap
- Form validation using model attributes
- SQL Server database integration
- Entity Framework Core migrations
- Recipe and ingredient management tables
- ASP.NET Core Identity integration

## Project Structure

```text
ReceipeVault1/
│
├── Controllers/
│   ├── HomeController.cs
│   ├── RecipesController.cs
│   └── IngredientsController.cs
│
├── Models/
│   ├── Recipe.cs
│   └── Ingredient.cs
│
├── Data/
│   └── ApplicationDbContext.cs
│
├── Views/
│   ├── Home/
│   ├── Recipes/
│   │   ├── Index.cshtml
│   │   ├── Create.cshtml
│   │   ├── Edit.cshtml
│   │   ├── Details.cshtml
│   │   └── Delete.cshtml
│   │
│   ├── Ingredients/
│   │   ├── Index.cshtml
│   │   ├── Create.cshtml
│   │   ├── Edit.cshtml
│   │   ├── Details.cshtml
│   │   └── Delete.cshtml
│   │
│   └── Shared/
│       └── _Layout.cshtml
│
├── wwwroot/
├── Migrations/
├── appsettings.json
├── Program.cs
└── README.md
```

## Database Configuration

The application uses Microsoft SQL Server and Entity Framework Core.

The database connection is configured through `DefaultConnection` in `appsettings.json`.

To create or update the database, open the Package Manager Console in Visual Studio and run:

```powershell
Add-Migration InitialCreate
Update-Database
```

If the initial migration already exists, do not create it again. Use `Update-Database` to apply pending migrations.

A valid SQL Server connection string must be configured before running the application.

## How to Run the Project

1. Clone or download the GitHub repository.
2. Open `ReceipeVault1.sln` in Visual Studio.
3. Restore the required NuGet packages.
4. Configure the SQL Server connection string.
5. Apply any pending Entity Framework Core migrations.
6. Build the solution.
7. Run the application using HTTPS.
8. Use the navigation bar to access Recipes and Ingredients.

## Example Recipe

**Recipe Name:** Butter Chicken

**Description:** A creamy Indian chicken curry prepared using tomatoes, butter, cream, and aromatic spices.

**Cooking Time:** 45 minutes

**Ingredients:**

| Ingredient | Quantity | Unit |
|---|---:|---|
| Chicken Breast | 500 | g |
| Butter | 50 | g |
| Heavy Cream | 200 | ml |
| Tomato Puree | 250 | ml |
| Yogurt | 100 | g |
| Garlic | 4 | cloves |
| Garam Masala | 2 | tsp |
| Salt | 1 | tsp |

## Testing

The following functionality was implemented for testing:

- Creating recipes and ingredients
- Displaying stored records from SQL Server
- Editing existing records
- Viewing recipe and ingredient details
- Deleting records
- Associating ingredients with their recipes
- Checking required form fields

## Future Improvements

Possible future improvements include:

- Uploading recipe images
- Searching and filtering recipes
- Categorizing recipes by cuisine
- Adding preparation difficulty levels
- Allowing users to save favourite recipes
- Improving the mobile interface

## Author

**Gurinder Meelu**  
**Student ID:** 200622633  
**College:** Georgian College  
**Course:** COMP2084 – Server-Side Scripting  
**Assignment:** Assignment 2 – Dynamic ASP.NET MVC Site

## Conclusion

Recipe Vault demonstrates the use of ASP.NET Core MVC, Entity Framework Core, Razor Views, and SQL Server to build a database-driven web application.

Through this project, I gained practical experience implementing CRUD operations, managing database relationships, creating MVC controllers and views, and connecting a web application to SQL Server.