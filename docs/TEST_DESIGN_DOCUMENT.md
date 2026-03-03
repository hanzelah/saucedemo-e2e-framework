# Test Design Document — Saucedemo UI Automation

**Project:** Saucedemo E-Commerce UI Test Automation  
**Candidate:** Muhd Hanzelah Zameer Khan  
**Role:** Senior QA Engineer  
**Target Application:** [Saucedemo](https://www.saucedemo.com/)  
**Version:** 1.0  
**Date:** March 4, 2026  

---

## 1. Executive Summary

This document outlines the test design, strategy, and rationale for automating UI tests against Saucedemo, a demo e-commerce application. The design supports **cross-platform**, **cross-browser**, **HTML validity**, **accessibility**, and **functional** quality dimensions while aligning with business use cases and risk-based prioritization.

---

## 2. Test Case Description — Features Under Test

### 2.1 In-Scope Functionality

| Area | Features | Business Relevance |
|------|----------|---------------------|
| **Authentication** | Valid login, invalid credentials, empty fields, locked-out user | Entry point; security and UX |
| **Product Catalog** | Listing, sorting (A–Z, Z–A, price low–high, high–low) | Core browsing and discovery |
| **Cart** | Add single/multiple items, remove items, badge count | Revenue path and user trust |
| **Checkout** | Full flow, form validation (missing/invalid fields), cancel | Revenue-impacting; compliance |
| **UI & Quality Dimensions** | Cross-browser, cross-platform, HTML validity, accessibility | Quality, compliance, inclusivity |

### 2.2 Out-of-Scope (Explicitly Excluded)

- **Performance testing** (load, stress) — separate initiative
- **Security testing** (penetration, OWASP) — dedicated security team
- **API testing** — covered by separate API automation suite
- **Visual regression** (pixel-perfect) — optional future phase

---

## 3. Test Strategy

### 3.1 Risk-Based Prioritization

| Priority | Area | Reason | Test Focus |
|----------|------|--------|------------|
| **P0** | Login | Single entry point; blocks all flows | Valid/invalid/empty/locked-out |
| **P0** | Checkout | Direct revenue impact | Happy path, validation, cancel |
| **P1** | Cart management | Core conversion path | Add, remove, count |
| **P1** | Sorting | Discovery and usability | All sort options |
| **P2** | UI/HTML/A11y | Compliance and inclusivity | Cross-browser, HTML5, a11y checks |

### 3.2 Test Types Covered

- **Functional:** Positive flows (login, add to cart, checkout).
- **Negative:** Invalid credentials, empty required fields, locked-out user.
- **Boundary:** Empty cart, single item, max quantity where applicable.
- **UI validation:** Elements visible, enabled, labels and messages correct.
- **Cross-browser:** Chrome, Edge, Firefox (config-driven).
- **Cross-platform:** Windows, macOS, Linux (where CI/agents run).
- **HTML validation:** Critical pages checked for well-formedness and key semantics (where feasible).
- **Accessibility:** Focus management, ARIA, basic keyboard/screen-reader considerations (e.g., error messages associated with fields).

### 3.3 Automation Approach

- **Tool:** Selenium WebDriver — industry standard, multi-browser, strong .NET support.
- **Pattern:** Page Object Model (POM) — separation of locators/actions from test logic; easier maintenance and reuse.
- **Waits:** Explicit waits only (no `Thread.Sleep`) — reliability and speed.
- **Configuration:** `appsettings.json` for URL, browser, headless, timeouts — no hard-coded values in code.
- **Execution:** NUnit with optional parallelization; multi-browser via configuration.

---

## 4. Quality Dimensions (Beyond Functional)

### 4.1 Cross-Platform Compatibility

- **Strategy:** Run the same test suite on Windows, macOS, and Linux (e.g., GitHub Actions matrix).
- **Scope:** Verify login, cart, and checkout flows on each OS to catch OS-specific driver or layout issues.
- **Rationale:** Users access the app from multiple operating systems; we must ensure consistent behavior.

### 4.2 Cross-Browser Compatibility

- **Browsers:** Chrome, Edge, Firefox (WebDriverManager for driver management).
- **Strategy:** Single suite, browser selected via config; CI can run multiple browser jobs.
- **Rationale:** Different rendering and JavaScript behavior; critical for e-commerce reach.

### 4.3 HTML Validation

- **Strategy:** Where practical, validate that key pages return valid HTML (e.g., login, inventory, checkout). Options: run a local validator or assert on critical structure (e.g., form present, required attributes).
- **Rationale:** Valid HTML improves rendering, SEO, and compatibility with assistive technologies.

### 4.4 Accessibility (A11y) Validation

- **Strategy:** 
  - Ensure error messages are programmatically associated with inputs (e.g., `aria-describedby` or matching labels).
  - Check that key actions (login, add to cart, checkout) are keyboard-accessible and that focus order is logical.
  - Optional: integrate a lightweight a11y check (e.g., axe-core or similar) on critical pages.
- **Rationale:** Legal and ethical requirement; aligns with WCAG and inclusive design.

### 4.5 Other Quality Dimensions

- **Consistency:** Same test steps and assertions across browsers and platforms.
- **Maintainability:** POM, config-driven behavior, and clear naming to reduce fragility.
- **Traceability:** Test case IDs (e.g., TC_LOGIN_01) in code and reports for mapping to requirements.

---

## 5. Rationale for Choices

### 5.1 Why Selenium WebDriver

- Widely adopted, stable, and well-documented for .NET.
- Native support for Chrome, Edge, Firefox; no vendor lock-in.
- Aligns with “industry best practices” and “scalability” evaluation criteria.

### 5.2 Why Page Object Model

- Separates “what we do” (actions) from “how we find elements” (locators) and “what we assert” (tests).
- Reduces duplication and improves readability; changes in UI require updates in one place (page classes).
- Demonstrates senior-level design (separation of concerns, maintainability).

### 5.3 Why Explicit Waits Only

- `Thread.Sleep` is brittle and slows execution; explicit waits (e.g., `WebDriverWait`) are condition-based and faster.
- Centralized in a `WaitHelper` for consistency and reuse.

### 5.4 Why Configuration-Driven Execution

- `appsettings.json` allows switching browser, base URL, and headless without code changes — essential for CI and multiple environments.
- Shows enterprise-style design and environment flexibility.

### 5.5 Why These Test Cases Are Prioritized

- **Login (P0):** Unblocks all other scenarios; security and first impression.
- **Checkout (P0):** Direct impact on revenue and trust; form validation prevents bad data and abandoned carts.
- **Cart (P1):** Core path between catalog and checkout.
- **Sorting (P2):** Enhances usability but does not block purchase.

---

## 6. Test Environment and Assumptions

- **Base URL:** https://www.saucedemo.com/
- **Browsers:** Chrome (default), Edge, Firefox — latest stable versions managed by WebDriverManager.
- **Test Data:** Standard Saucedemo users (e.g., `standard_user`, `locked_out_user`); credentials in configuration or test data layer, not hard-coded in tests.
- **Execution:** Local and CI (e.g., GitHub Actions); headless supported for CI.

---

## 7. Success Criteria

- All P0 and P1 test cases automated and passing on at least one browser (Chrome) by delivery.
- Framework supports running the same tests on Edge and Firefox via configuration.
- Test design document and structured test cases document are included in the repository (text form).
- Code follows POM, explicit waits, and config-driven setup; no hard-coded credentials or URLs in test logic.

---

## 8. References

- Saucedemo: https://www.saucedemo.com/
- Selenium .NET: https://www.selenium.dev/documentation/webdriver/
- NUnit: https://nunit.org/
- WCAG 2.x (for accessibility strategy): https://www.w3.org/WAI/WCAG21/quickref/

---

*Document prepared for Sparkrock Senior QA Engineer assessment. Candidate: Muhd Hanzelah Zameer Khan.*
