# ArrayMapper

A high-performance, generic .NET library for mapping string arrays to strongly-typed C# objects with automatic type conversion and validation.

## 🎯 Overview

ArrayMapper provides a simple, efficient way to convert string arrays into DTOs (Data Transfer Objects) using reflection with intelligent caching. Perfect for parsing CSV rows, API responses, or any scenario where you need to transform array data into typed objects.

## ✨ Features

- **Generic Implementation**: One mapper class works with all your DTOs
- **High Performance**: Property reflection is cached per type for optimal performance
- **Automatic Type Conversion**: Converts strings to appropriate types (int, decimal, DateTime, bool, etc.)
- **Built-in Validation**: Support for custom property setters with validation logic
- **Thread-Safe**: Uses `ConcurrentDictionary` for safe concurrent access
- **Zero Dependencies**: Pure .NET 8.0 implementation with no external packages

## 🚀 Getting Started

### Prerequisites

- .NET 8.0 SDK or later

### Installation

Clone the repository and reference the `ArrayMapper` project in your solution: