# Recipe Vault

**COMP 2084 – Web Programming | Assignment 1**

**Student Name:** Gurinder Meelu  
**Student ID:** 200622633  
**College:** Georgian College

## Project Description

Recipe Vault is an ASP.NET Core MVC web application developed using C# and SQL Server. The purpose of this project is to organize and manage cooking recipes and their ingredients in a structured database.

The application stores recipe details such as names, descriptions, cooking times, and preparation instructions. Each recipe can have multiple ingredients, including their quantities and measurement units.

## Technologies Used

- ASP.NET Core MVC
- C#
- Entity Framework Core
- SQL Server
- HTML, CSS, and Bootstrap
- ASP.NET Core Identity
- Visual Studio
- GitHub

## Database Models

The application contains two main models:

**1. Recipe**

- RecipeId (Primary Key)
- Name
- Description
- CookingTime
- Instructions

**2. Ingredient**

- IngredientId (Primary Key)
- Name
- Quantity
- Unit
- RecipeId (Foreign Key)

### Database Relationship

The Recipe and Ingredient models have a one-to-many relationship. One recipe can contain multiple ingredients, while each ingredient record belongs to one recipe.

## Application Features

- ASP.NET Core MVC project structure
- Individual User Accounts authentication
- SQL Server database integration
- Recipe and Ingredient models with data validation
- One-to-many database relationship
- Customized homepage describing the application
- Responsive navigation bar using Bootstrap
- Footer displaying student and course information

## How to Run the Project

1. Clone or download the GitHub repository.
2. Open the solution file in Visual Studio.
3. Restore the required NuGet packages.
4. Configure the SQL Server connection string in `appsettings.json`.
5. Apply existing Entity Framework Core migrations using `Update-Database` in the Package Manager Console.
6. Run the application using HTTPS.

## Project Purpose

This project was created as part of COMP 2084 Assignment 1 to demonstrate ASP.NET Core MVC application setup, database model creation, relationships between tables, and basic website customization.

## Author

Gurinder Meelu  
Georgian College  
COMP 2084 – Web Programming

## GitHub Repository

https://github.com/gurinder295/ReceipeVault1
