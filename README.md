<div align="center" style="background-color:#0d1117;"><img alt="Velozient's logo" src="https://github.com/user-attachments/assets/8783a0b0-b198-4cd9-9be4-b43617e7f184"/></div>

# Senior Full Stack Developer - Coding Exercise

> [!Warning]
> This challenge is owned by a **Velozient client** and its content is confidential

## Overview

Build a simple **Invoice Approval Workflow** system that demonstrates your problem-solving approach and technical skills. This exercise should take a few hours to complete.

The goal is to see how you think through a real-world business problem and implement a clean, testable solution.

## The Problem: Invoice Approval Workflow

You need to build a system that routes invoices through an approval workflow based on business rules.

### Business Rules

An invoice must be approved by the appropriate people based on these rules:

**Core Rules (Amount-based routing):**

* Invoices under $1,000: Requires 1 approval (Manager)
* Invoices $1,000 - $9,999: Requires 2 approvals (Manager + Director)
* Invoices $10,000+: Requires 3 approvals (Manager + Director + VP)

Exception Rule (Preferred Vendor):

* Invoices from "preferred vendors" must skip the first approval level
* Example: A $5,000 invoice from a preferred vendor only needs Director approval (skips Manager)
* Example: A $15,000 invoice from a preferred vendor needs Director + VP (skips Manager)

### Your Task: Build a Simple Invoice Approval System

Create a minimal full-stack application with:

**Backend (.NET API):**

1. Create an endpoint: `POST /api/invoices/determine-approvers`
2. Input: Invoice object with:
   1. `amount` (decimal)
   2. `isPreferredVendor` (boolean)
3. Output: List of required approvers (e.g., `["Manager", "Director"]`)
4. Implement the business rules above

**Frontend (Vue.js or React):**

1. Create a simple form to input:
   1. Invoice amount
   2. Checkbox for "Preferred Vendor"
2. Display the required approvers returned from the API
3. Show a visual approval workflow (e.g., boxes or badges for each approver)
4. Keep it simple - basic styling is fine

## Technical Requirements

**Backend**:

* **.NET 8.0** (or .NET 6+)
* ASP.NET Core Web API (minimal API or controllers - your choice)
* No database required - just in-memory logic
* Run on `http://localhost:5000` (or any port)

**Frontend**:

* **Vue.js (v2 or v3) or React** (your choice)
* Plain HTML/CSS or Vuetify (your choice)
* **Axios** for API calls
* Run on any port (e.g., `http://localhost:8080`)

**Keep It Simple**:

* No authentication
* No database
* No Docker (unless you want to)
* Focus on the logic and code structure

## Example Scenarios

To help you understand the expected behavior:

| Invoice Amount | Preferred Vendor? | Expected Result |
| -------------- | ----------------- | --------------- |
| $500           | No                | Manager     |
| $500           | Yes               | _(skips Manager, amount too low for next level)_              |
| $5,000         | No                | Manager, Director |
| $5,000         | Yes               | Director _(skips Manager)_   |
| $15,000        | No                | Manager, Director, VP |
| $15,000        | Yes               | Director, VP _(skips Manager)_      |

## Important Constraints

* **Time limit**: Don't spend more than a few hours on this exercise 
* **Scope**: We want a working end-to-end solution, but keep it simple
* **No database**: Just in-memory logic
* **No authentication**: Skip all security concerns
* **It doesn't need to be perfect**: Clean, working code > fancy features

## Why this exercise?

This mirrors real challenges in our codebase:

* Business rules that need to be implemented cleanly
* Logic that might change or expand in the future
* Need for testable, maintainable code
* Full-stack integration between API and UI

## Submission instructions

Code your solution in the `main` branch of this repository, and include any documentation you think is necessary to help us understand and run your solution.

When you finish the challenge, please inform your contact at Velozient.

---

**Good luck! Focus on clean, working code over fancy features.**
