# Structured Test Cases — Saucedemo

**Project:** Saucedemo UI Automation  
**Candidate:** Muhd Hanzelah Zameer Khan  
**Version:** 1.0  
**Date:** March 4, 2026  

---

## Format Legend

- **ID:** Unique test case identifier  
- **Priority:** P0 (Critical), P1 (High), P2 (Medium)  
- **Type:** Functional (F), Negative (N), Boundary (B), UI (UI), Accessibility (A11y), Cross-Browser (CB)  
- **Preconditions:** State required before execution  
- **Steps:** Numbered actions  
- **Expected Result:** Observable outcome for pass criteria  

---

## 1. Login Test Cases

### TC_LOGIN_01 — Valid Login

| Attribute | Value |
|-----------|--------|
| **ID** | TC_LOGIN_01 |
| **Title** | Valid Login — Standard User |
| **Priority** | P0 |
| **Type** | F |
| **Preconditions** | User is on Saucedemo login page; valid credentials available. |
| **Test Data** | Username: `standard_user`, Password: `secret_sauce` |

**Steps:**

1. Navigate to https://www.saucedemo.com/
2. Enter username in the Username field.
3. Enter password in the Password field.
4. Click the Login button.

**Expected Result:**

- User is redirected to the inventory/products page (URL contains `/inventory.html`).
- Products (e.g., “Sauce Labs Backpack” or similar) are displayed.
- No error message is shown.

---

### TC_LOGIN_02 — Invalid Password

| Attribute | Value |
|-----------|--------|
| **ID** | TC_LOGIN_02 |
| **Title** | Invalid Password — Error Message Displayed |
| **Priority** | P0 |
| **Type** | N |
| **Preconditions** | User is on Saucedemo login page. |
| **Test Data** | Username: `standard_user`, Password: `invalid_password` |

**Steps:**

1. Navigate to https://www.saucedemo.com/
2. Enter username in the Username field.
3. Enter invalid password in the Password field.
4. Click the Login button.

**Expected Result:**

- User remains on the login page.
- An error message is displayed (e.g., “Username and password do not match any user in this service”).
- Error is associated with the form/field for accessibility (e.g., visible and readable by assistive tech).

---

### TC_LOGIN_03 — Empty Username

| Attribute | Value |
|-----------|--------|
| **ID** | TC_LOGIN_03 |
| **Title** | Empty Username — Required Field Validation |
| **Priority** | P1 |
| **Type** | N |
| **Preconditions** | User is on Saucedemo login page. |
| **Test Data** | Username: (empty), Password: `secret_sauce` |

**Steps:**

1. Navigate to https://www.saucedemo.com/
2. Leave Username field empty.
3. Enter password in the Password field.
4. Click the Login button.

**Expected Result:**

- User remains on the login page.
- A validation/error message is displayed (e.g., “Username is required” or equivalent).
- Username field is identifiable (e.g., label or placeholder) for UI and a11y.

---

### TC_LOGIN_04 — Locked Out User

| Attribute | Value |
|-----------|--------|
| **ID** | TC_LOGIN_04 |
| **Title** | Locked Out User — Blocked Login |
| **Priority** | P1 |
| **Type** | N |
| **Preconditions** | User is on Saucedemo login page. |
| **Test Data** | Username: `locked_out_user`, Password: `secret_sauce` |

**Steps:**

1. Navigate to https://www.saucedemo.com/
2. Enter username `locked_out_user`.
3. Enter password.
4. Click the Login button.

**Expected Result:**

- User remains on the login page.
- Error message indicates user is locked out (e.g., “Sorry, this user has been locked out.”).

---

## 2. Cart Test Cases

### TC_CART_01 — Add Single Item to Cart

| Attribute | Value |
|-----------|--------|
| **ID** | TC_CART_01 |
| **Title** | Add Single Item to Cart |
| **Priority** | P1 |
| **Type** | F |
| **Preconditions** | User is logged in as `standard_user` and on the inventory page. |
| **Test Data** | Product: e.g., “Sauce Labs Backpack” (first product or by name). |

**Steps:**

1. From inventory page, note the first product’s name (or use a known product).
2. Click “Add to cart” for that product.
3. Verify the cart badge/count updates (e.g., shows “1”).
4. Navigate to cart page.

**Expected Result:**

- Cart badge shows count 1.
- Cart page lists exactly one item matching the added product name.
- “Remove” button is available for that item.

---

### TC_CART_02 — Remove Item from Cart

| Attribute | Value |
|-----------|--------|
| **ID** | TC_CART_02 |
| **Title** | Remove Item from Cart |
| **Priority** | P1 |
| **Type** | F |
| **Preconditions** | User is logged in; one item is already in the cart. |
| **Test Data** | One product added (e.g., “Sauce Labs Backpack”). |

**Steps:**

1. Open cart page with one item.
2. Click “Remove” for that item.
3. Verify cart badge and cart contents.

**Expected Result:**

- Cart badge no longer shows the item (count 0 or badge hidden).
- Cart page shows no items (or “Remove” no longer present for that product).

---

## 3. Checkout Test Cases

### TC_CHECKOUT_01 — Successful Purchase (Full Flow)

| Attribute | Value |
|-----------|--------|
| **ID** | TC_CHECKOUT_01 |
| **Title** | Successful Purchase — Full Checkout Flow |
| **Priority** | P0 |
| **Type** | F |
| **Preconditions** | User is logged in; at least one item in cart. |
| **Test Data** | First name: `John`, Last name: `Doe`, ZIP: `12345`. |

**Steps:**

1. Add one product to cart and go to cart.
2. Click “Checkout”.
3. Enter first name, last name, and ZIP code.
4. Click “Continue”.
5. Verify order summary (product, price).
6. Click “Finish”.

**Expected Result:**

- Confirmation page is displayed (e.g., “Thank you for your order!” or similar).
- URL or content indicates completion (e.g., `/checkout-complete.html`).
- No validation errors during the flow.

---

### TC_CHECKOUT_02 — Missing First Name — Validation

| Attribute | Value |
|-----------|--------|
| **ID** | TC_CHECKOUT_02 |
| **Title** | Missing First Name — Form Validation |
| **Priority** | P1 |
| **Type** | N |
| **Preconditions** | User is on checkout step one (information page); cart has at least one item. |
| **Test Data** | First name: (empty), Last name: `Doe`, ZIP: `12345` |

**Steps:**

1. Proceed to checkout information page.
2. Leave First name empty; fill Last name and ZIP.
3. Click “Continue”.

**Expected Result:**

- User remains on checkout information page.
- Error message indicates first name is required (e.g., “First Name is required”).
- Focus/error is associated with First name field where applicable (a11y).

---

### TC_CHECKOUT_03 — Cancel Checkout

| Attribute | Value |
|-----------|--------|
| **ID** | TC_CHECKOUT_03 |
| **Title** | Cancel Checkout — Return to Cart |
| **Priority** | P2 |
| **Type** | F |
| **Preconditions** | User is on checkout information or summary page. |
| **Test Data** | N/A |

**Steps:**

1. From cart, click “Checkout”.
2. On information page, click “Cancel” (or “Cancel” on summary if applicable).

**Expected Result:**

- User is returned to cart page.
- Cart still contains the same items; no order is placed.

---

## 4. Sorting Test Cases

### TC_SORT_01 — Sort Products A–Z

| Attribute | Value |
|-----------|--------|
| **ID** | TC_SORT_01 |
| **Title** | Sort Products by Name A–Z |
| **Priority** | P2 |
| **Type** | F, UI |
| **Preconditions** | User is logged in and on inventory page. |
| **Test Data** | N/A |

**Steps:**

1. Open inventory page.
2. Select sort option “Name (A to Z)” (or equivalent).
3. Read product names in order.

**Expected Result:**

- Products are listed in ascending alphabetical order by name.

---

### TC_SORT_02 — Sort Products by Price Low to High

| Attribute | Value |
|-----------|--------|
| **ID** | TC_SORT_02 |
| **Title** | Sort Products by Price Low to High |
| **Priority** | P2 |
| **Type** | F, UI |
| **Preconditions** | User is logged in and on inventory page. |
| **Test Data** | N/A |

**Steps:**

1. Open inventory page.
2. Select sort option “Price (low to high)”.
3. Read prices in order.

**Expected Result:**

- Product prices are in ascending order.

---

## 5. Cross-Browser & Quality Dimension Test Cases

### TC_CB_01 — Login Flow on Chrome

| Attribute | Value |
|-----------|--------|
| **ID** | TC_CB_01 |
| **Title** | TC_LOGIN_01 executed on Chrome |
| **Priority** | P1 |
| **Type** | CB |
| **Preconditions** | Framework configured for Chrome. |
| **Test Data** | Same as TC_LOGIN_01. |

**Steps:** Same as TC_LOGIN_01.  
**Expected Result:** Same as TC_LOGIN_01; no browser-specific failures.

---

### TC_CB_02 — Login Flow on Edge

| Attribute | Value |
|-----------|--------|
| **ID** | TC_CB_02 |
| **Title** | TC_LOGIN_01 executed on Edge |
| **Priority** | P2 |
| **Type** | CB |
| **Preconditions** | Framework configured for Edge. |
| **Test Data** | Same as TC_LOGIN_01. |

**Steps:** Same as TC_LOGIN_01.  
**Expected Result:** Same as TC_LOGIN_01; no browser-specific failures.

---

### TC_A11Y_01 — Login Error Message Exposed to Assistive Tech

| Attribute | Value |
|-----------|--------|
| **ID** | TC_A11Y_01 |
| **Title** | Invalid login error is visible and in DOM after failed login |
| **Priority** | P2 |
| **Type** | A11y, UI |
| **Preconditions** | User is on login page. |
| **Test Data** | Invalid credentials. |

**Steps:**

1. Perform invalid login (TC_LOGIN_02 steps).
2. Locate the error message element in the DOM.
3. Verify it is visible (displayed and not hidden from screen readers).

**Expected Result:**

- Error message element is present, visible, and contains the expected text (supports a11y and UI validation).

---

## 6. Test Case Summary

| ID | Title | Priority | Type |
|----|--------|----------|------|
| TC_LOGIN_01 | Valid Login | P0 | F |
| TC_LOGIN_02 | Invalid Password | P0 | N |
| TC_LOGIN_03 | Empty Username | P1 | N |
| TC_LOGIN_04 | Locked Out User | P1 | N |
| TC_CART_01 | Add Single Item | P1 | F |
| TC_CART_02 | Remove Item | P1 | F |
| TC_CHECKOUT_01 | Successful Purchase | P0 | F |
| TC_CHECKOUT_02 | Missing First Name | P1 | N |
| TC_CHECKOUT_03 | Cancel Checkout | P2 | F |
| TC_SORT_01 | Sort A–Z | P2 | F, UI |
| TC_SORT_02 | Sort Price Low–High | P2 | F, UI |
| TC_CB_01 | Login on Chrome | P1 | CB |
| TC_CB_02 | Login on Edge | P2 | CB |
| TC_A11Y_01 | Login Error A11y | P2 | A11y, UI |

---

*Prepared for Sparkrock Senior QA Engineer assessment. Candidate: Muhd Hanzelah Zameer Khan.*
