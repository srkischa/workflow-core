# Modernization direction

This fork is being updated in focused steps. This document describes the intended direction; it does not mean the migration is already complete.

## Target frameworks

- Support .NET 10 and .NET 11 (`net10.0` and `net11.0`).
- Remove the .NET Standard 2.0 target. This fork is intended for applications using the supported .NET versions, not older runtimes that depended on .NET Standard compatibility.

## JSON serialization

- Replace Newtonsoft.Json as Workflow Core's built-in JSON serializer with `System.Text.Json`.
- Keep serialization replaceable. Applications should be able to register a serializer through dependency injection rather than having Workflow Core bind serialization behavior directly to `System.Text.Json`.
- Document the registration API and provider behavior after the implementation settles, including which JSON workflows and persistence providers use it.

## Compatibility

Changing target frameworks and JSON serialization can affect package consumers and the format of persisted workflow data. Existing Newtonsoft.Json configuration, such as the Entity Framework `SerializationBinder` example in [the persistence guide](docs/persistence.md), describes the current implementation and is retained as legacy guidance while the migration is underway. It is not the design for the new serializer registration API.

The serializer API and persisted-data migration guidance will be updated alongside the implementation. Do not assume that changing serializers will automatically convert existing persisted records.

## Current status

Core, extension, provider, sample, and test projects now target `net10.0` and `net11.0`; older target frameworks have been removed. The JSON serializer migration has not started yet and will be handled separately.
