Это pet-проект, который разрабатывался в команде с SRE'шником.
- Это основной сервис системы Phoenix IMP (Incident Management Planform).
- Архитектурные решение по проекту и сама разработка полностью моих рук дело, SRE выступал как некий заказчик.
- Проект незавершенный, но может выступить как показатель моих умений.
- Проект в этом репозитории нельзя запустить или как-то использовать без доработок.

> Ниже краткая сводка по проекту от ЛЛМки

# Phoenix Core

`Phoenix Core` — backend-сервис на ASP.NET Core с gRPC API для управления пользователями, командами, юнитами, инцидентами и сменами. Проект построен по layered/onion-подходу: доменная логика и application-слой отделены от инфраструктуры и транспорта.

## Что внутри

- `Phoenix.Core.API` — точка входа, gRPC-хост и DI-композиция.
- `Phoenix.Core.Application` — CQRS-обработчики на MediatR, DTO, исключения, абстракции.
- `Phoenix.Core.Domain` — доменные сущности, value objects и события.
- `Phoenix.Core.Persistence` — EF Core + PostgreSQL.
- `Phoenix.Core.MessageBroker` — интеграция с Kafka.
- `Phoenix.Core.Scheduler` — фоновые задачи на Quartz.
- `Phoenix.Core.Protos` и каталог `Protos/` — protobuf-контракты.
- `Phoenix.Core.Api.Test` — интеграционные тесты API.

Основные gRPC-сервисы:
- `UserService`
- `IncidentService`
- `UnitService`
- `TeamService`
- `ShiftService`

## Технологии

- .NET 10
- ASP.NET Core gRPC
- MediatR
- Entity Framework Core + PostgreSQL
- Quartz
- Kafka
- xUnit

## Структура решения

```text
Phoenix.Core/
  Core/
    Phoenix.Core.Domain
    Phoenix.Core.Application
  Persistence/
    Phoenix.Core.Persistence
  Infrastructure/
    Phoenix.Core.MessageBroker
    Phoenix.Core.Scheduler
  Presentation/
    Phoenix.Core.API
    Phoenix.Core.Protos
  Test/
    Phoenix.Core.Api.Test
```

Подробное описание архитектуры (этот документ тоже сгенерирован): [Docs/Solution-Architecture.md](Docs/Solution-Architecture.md)

p.s Оригинальный репозиторий лежит в "Корпоративном гитлабе" если можно так выразиться, я скопировал его в публичный доступ лишь для демонстрации умений. И ещё момент, скопировал не без согласия заинтересованных в этом проекте лиц)
