# Product Movement Tracker

A C# Windows Forms application for managing products, categories, and inventory movements with user authentication and role-based access control.

## Features

- **User Authentication**: Secure login system with different user roles
- **Product Management**: Create, update, and delete products with categorization
- **Inventory Tracking**: Monitor product movements and stock changes
- **Category Management**: Organize products by categories
- **Role-Based Access**: Admin and Manager roles with different permission levels
- **User Management**: Manage system users and their permissions

## Project Structure

```
projet_gl/
├── Data/                  # Repository classes for database operations
│   ├── AuthRepository.cs
│   ├── UserRepository.cs
│   ├── ProductRepository.cs
│   ├── CategoryRepository.cs
│   ├── MovementRepository.cs
│   └── DatabaseHelper.cs
├── Forms/                 # UI Forms
│   ├── LoginForm.cs
│   ├── UserForm.cs
│   ├── ProductForm.cs
│   ├── MovementForm.cs
│   └── CategoryForm.cs
├── Models/                # Data models
│   ├── Utilisateur.cs
│   ├── Admin.cs
│   ├── Gestionnaire.cs
│   ├── Product.cs
│   ├── Category.cs
│   └── Movement.cs
├── Services/              # Business logic services
├── App.config             # Application configuration
└── Program.cs             # Entry point
```

## Technologies

- **Language**: C#
- **Framework**: .NET Framework 4.5+
- **UI**: Windows Forms
- **Database**: (SQL Server or configured in App.config)

## Getting Started

### Prerequisites

- Visual Studio 2015 or later
- .NET Framework 4.5+
- Database configured in App.config

### Installation

1. Clone the repository
```bash
git clone https://github.com/koussamohamedanis-lab/product-movement-tracker.git
```

2. Open the solution file
```bash
projeto_gl.sln
```

3. Update the database connection string in `App.config`

4. Build and run the application

## Usage

1. Launch the application
2. Log in with your credentials
3. Manage products, categories, and inventory movements based on your role

## Roles

- **Admin**: Full system access, user management
- **Manager (Gestionnaire)**: Product and movement management

## License

This project is licensed under the MIT License - see the LICENSE file for details.

## Author

Koussam Mohamed Anis

## Contact

For questions or suggestions, please open an issue on GitHub.
