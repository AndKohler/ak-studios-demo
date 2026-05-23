# AK Studios - E-Commerce Demo Project

Welcome to **AK Studios**, a demonstration e-commerce project featuring a React frontend and multiple ASP.NET Core web API microservices on the backend. 

## 🔗 Project Links
* **Live Frontend Demo:** [ak-studios.vercel.app](https://ak-studios.vercel.app/) *(Uses hardcoded/fake data for preview purposes)*
* **Source Code Repository:** [github.com/AndKohler/ak-studios](https://github.com/AndKohler/ak-studios)

---

## 🏗️ Project Structure

This repository contains the front-end application and the three backend services organized into folders:

```text
ak-studios/
├── frontend/			# React (Vite) Frontend Application
├── backend/
│   ├── ProductService/		# ASP.NET Core Web API (Manages products & catalog)
│   ├── GalleryService/		# ASP.NET Core Web API (Manages gallery images & titles)
│   └── CartService/		# ASP.NET Core Web API (Processes checkout orders)
└── DB/				# Local SQL Server database folder (Git ignored)
