# Modernization direction

This fork is being updated in focused steps. This document describes the intended direction; it does not mean the migration is already complete.

## Target frameworks

- Support .NET 10 and .NET 11 (`net10.0` and `net11.0`).
- Remove the .NET Standard 2.0 target. This fork is intended for applications using the supported .NET versions, not older runtimes that depended on .NET Standard compatibility.
- Centralize target frameworks and nullable compiler settings in the repository-level `Directory.Build.props`.

## JSON serialization

- Use `System.Text.Json` as the built-in serializer.
- Keep serialization replaceable through `IWorkflowSerializer` and dependency injection.
- Route workflow data, JSON DSL loading, web request data, persistence providers, and lifecycle event providers through the configured serializer.

## Build configuration

- Manage package versions centrally in `Directory.Packages.props`. Projects keep package references without inline version values.
- Enable nullable reference analysis through the shared build properties and adopt annotations as code is maintained.

## Compatibility

Changing target frameworks and JSON serialization can affect package consumers and persisted workflow data. The default serializer can read common Newtonsoft.Json `$type` and `$values` metadata shapes, but its new writes use a different format for polymorphic values. Custom serializers and existing records must be checked for compatibility before rollout. The [persistence guide](docs/persistence.md) describes registration and migration considerations.

## Current status

All projects target `net10.0` and `net11.0`. Newtonsoft.Json has been removed from project package references and JSON call sites; the built-in serializer is registered through `IWorkflowSerializer` and can be replaced through dependency injection. Package versions are centralized, and nullable reference analysis is enabled. The full solution builds for both target frameworks. Unit, integration, SQLite, and AI test suites pass for both frameworks (146 tests per framework). Container-backed provider tests still require a Docker daemon and were not verified in this environment. Nullable analysis currently reports warnings in existing application and test code; those can be addressed incrementally.
