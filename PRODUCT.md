# Product

<!-- impeccable:product-schema 1 -->

## Platform

web

## Users

Parcel center staff use ParcelFlow to handle fulfillment work across office and floor roles. The application includes workflows for packing, sorting, shipping, supervision, and administration. Course reviewers and instructors evaluate the application as a laboratory project, but are not its primary operational users.

## Product Purpose

ParcelFlow is a business-process simulation for a small parcel processing center. It models order fulfillment from intake through packing, conveyor movement, sorting, shipment handover, and exception resolution. It exists to demonstrate realistic operational workflows and applied software engineering in a laboratory project; success means staff can work through connected business processes and reviewers can assess a running, explainable system.

## Positioning

ParcelFlow connects the parcel lifecycle across office and floor workstations in one application. Conveyor and sorting activity is represented by application data and controlled simulation/actions; the initial product does not connect to warehouse hardware or external carrier networks.

## Operating Context

Staff work in office and floor workspaces. Office workflows include registers, reports, system and settings views; floor workstations support packing, sorting, and shipping tasks. The application has demo personas for packers, sorters, shipping clerks, supervisors, administrators, and viewers. Development uses a Vite-hosted React app with the ASP.NET Core API; the Windows desktop host packages the React interface in .NET MAUI HybridWebView.

## Capabilities and Constraints

- Manages customers, products, orders, packages, packing stations, conveyor lines, sorting zones, carriers, shipments, and operational exceptions.
- Models business state transitions and operational reporting rather than disconnected CRUD screens.
- Uses a React, TypeScript, and Vite frontend with an ASP.NET Core REST API and SQL Server-backed modular monolith.
- The required desktop host is a Windows .NET MAUI application using HybridWebView. The frontend can also run through Vite during development.
- Conveyor and sorting operations are simulated. No real PLC, industrial conveyor, warehouse hardware, or carrier network integration is in the initial scope.
- Demo authentication is development-only. Production authentication is not established by the current product scope.
- The product is intended to remain understandable and demonstrable during laboratory reviews.

## Brand Commitments

The product name is ParcelFlow. Existing operational terminology includes “Incidents” for exceptions and “Sortation” for sorting workflows. Existing demo role names and workflow labels should remain consistent with the application and its permission model.

## Evidence on Hand

- Canonical product, architecture, and course requirements: `docs/PROJECT_START_HERE.md`.
- Current implementation and workflow state: `docs/handoff-chatgpt/01_CURRENT_STATE.md`.
- User feedback and known gaps: `docs/handoff-chatgpt/03_USER_FEEDBACK_AND_GAPS.md`.
- A working React application with routes for dashboard, orders, customers, products, packing, shipments, exceptions, conveyors, reports, workstations, supervisor, system, and settings under `src/ParcelFlow.Web/src/routes/`.
- The repository contains implementation code and tests. Do not invent customer testimonials, real operating metrics, or production deployment claims.

## Product Principles

- Connect the order-to-shipment lifecycle across workspaces.
- Represent real business rules and state transitions in the product workflows.
- Make permissions reflect the staff roles and responsibilities.
- Keep simulated operations explicit and avoid implying real hardware or carrier integrations.
- Keep the system explainable and suitable for incremental laboratory demonstrations.
