# Elective Writeup

**Name:** Bradley Masciotra
**Date:** Monday, June 1st 2026

- **GitHub Repository:** https://github.com/bmasciotra/elective-take-home
- **Hosted Application:** https://pr-5d8db6b2e8bf4d2cbe819b8476c4d3b0.ecs.us-west-2.on.aws

> See [SETUP_GUIDE.md](./SETUP_GUIDE.md) for local development and deployment setup.

---

## Introduction

First off, I'd like to thank you for the opportunity to do this take-home assignment. I enjoyed working through the problem set and creating a small, workable application to showcase the kind of work I can bring to Elective.

The system uses a fairly simple stack: a React/TypeScript UI backed by a .NET API with PostgreSQL for persistence. It follows a straightforward client/server approach, and for simplicity's sake I leaned on common data structures like collections and classes to model the queue behavior.

## Brief Summary

With this project I focused on a small backend and an interactive UI that covers the main functionality cleanly. I chose this scope to show how I build out backend integrations, structure services and endpoints, and add testing workflows around them.

The backend enforces strongly typed request and response payloads, with validation running on top to route valid and invalid data down their appropriate paths. Invalid input is rejected via exceptions, caught and translated to appropriate status codes with descriptive messages rather than allowed to corrupt the queue state.

Readability was a priority throughout the project. I've added comments where they clarify intent, focusing on the reasoning behind a piece of logic rather than narrating what the code already says. I also hosted the application so the team has a working prototype to interact with, and included instructions in the codebase to run it locally.

On the UI side I used TypeScript to enforce my data at compile time rather than runtime. Every React component has an explicit props interface that defines the data it needs to function, so if anything invalid is passed the build will fail. I modelled the backend entities as typed DTOs (`WaitinglistDto`, `Cohort`) allowing the data-access methods to be strongly typed as well, so any field typo or mismatched shape gets caught before it runs. In a few places I used literal union types (`"add" | "dequeue"`) and enums/records to constrain values to a known set, so things like the action mode can't be mistyped or set to something invalid. Compiler flags and TypeScript linting handle the smaller logic and maintenance bugs, and since the build gates on `tsc -b`, any code with a known type error won't ship.

## AI Usage

### Driving

My approach when integrating the UI was to collaborate with AI to help debug and scale some common code so that I could deliver a working prototype for the team to interact with. I used it as a second set of eyes, with rules in place so that my own logic stayed in control. It wasn't there to design the algorithms, but to understand the problems I was working on and help me spot edge cases that came out of the logic.

### Front End/UI

With the position being predominantly backend focused, I wanted the main logic and thinking to be present there. I used Claude to create a basic design system (color palette, style guide, etc.) that I could then implement. I used AI to scale some boilerplate components so that I could focus on the UI/TypeScript logic, managing state and configuring the API integrations.

### Backend

When it comes to the backend I predominantly used AI to stub my edge cases for testing. I wanted to focus on the backend logic solely for the assignment, so I used it to stub my test cases, which I was then able to go and implement accordingly while ensuring each base was covered.

### Overriding AI

There were several points throughout the build where I chose to override AI suggestions in favour of my own logic. The most notable was around the rebalancing algorithm and the queue state management, where I wanted full ownership of the core logic rather than handing it off. AI would often suggest more abstract or "clever" solutions that didn't align with how I was modelling the cohorts and creators, so I kept it scoped to identifying edge cases and second-guessing my approach rather than dictating it. The focus was to implement a simple and readable solution that someone could easily look at and interpret while being optimal. I also overrode a number of front-end suggestions where the proposed components introduced unnecessary complexity, state, and sometimes bugs. Through constant review and gating (through a rule set) I was able to keep the UI logic lean and readable. The rule I set in place was simple: AI could assist in surfacing problems and scaling boilerplate, but the decision-making behind the algorithms, data modelling, and validation flow stayed with me to ensure the logic held steady and reflected my own reasoning.

## Edge Cases/Logic

The handling of edge cases came from a combination of front-end and backend constraints. On the backend I implemented constraints on the model level along with validation checks that throw custom exceptions. A global exception middleware catches these and maps each to the appropriate status code: business rule and validation failures return **400 Bad Request**, missing resources return **404 Not Found**, each with a descriptive message for the client, while a **500** is reserved for genuinely unexpected errors and returns a generic message so nothing internal leaks. On the UI, checks and constraints are enforced as well through the form interfaces and the pre-defined models. This gives two layers of validation so that no invalid data passes through the creation, enqueuing, or dequeuing of creators on the waitlist.

### From the edge cases specified

**Dequeue 0 Creators**
Blocked on two levels: a minimum value of 1 on the input element on the UI, and a backend check that throws a `BusinessException`, returning a 400 with a message. This ensures a user must specify at least 1 creator to perform a successful dequeue.

**Dequeue more than the total**
The backend rejects this with a 400 and a message asking for a valid amount, rather than silently clearing the queue, so the client always knows the request was out of range.

**Add 0 Creators**
Blocked on the backend with a check that rejects any amount of zero or less, throwing a `BusinessException` that returns a 400 with a message. The UI also enforces a minimum of 1 on the input, giving the same two-layer validation as the dequeue path.

**Capacity of 1**
The queue logic handles a capacity of 1 correctly, but I gate the configurable capacity to a range of 3–50, since trivially small cohorts aren't useful in practice (an assumption I made). This is enforced on two layers: a `[Range(3, 50)]` constraint on the model, and a service check that throws a `BusinessException` if the value falls outside that range. A default capacity of 10 is applied when none is given.

**Empty Cohorts**
When a waitlist is created, cohorts are auto-generated based on the number of creators provided and the waitlist's capacity. A waitlist with no cohorts isn't treated as invalid, since creators and cohorts can always be added to an existing waitlist later. From there the cohorts stay in sync with the queue: they're removed once they become empty and recreated as creators are added, based on the waitlist's capacity. For example, a waitlist with a capacity of 5 that gains 10 creators will create 2 cohorts of 5, and dequeuing all 10 removes those cohorts entirely. This keeps the queue compact, so there are never empty or partially-orphaned cohorts left behind.

### Other edge cases I identified

**Rebalancing the queue's order**
I added an `Order` attribute as another source of truth for a cohort's position within the waiting list. Rebalancing is the act of making sure each cohort follows the cohort rules, staying as filled as it can be with the available creators. Since creators are currently referenced as numbers, this was fairly straightforward. If creators were modelled as full entities in the future, the algorithm would need slight adjustments so that those enqueued earlier are prioritized for the available spots.

**Deletion**
I added delete functionality so that the data can be cleaned up as you interact with the application. One edge case I found here was that a waitlist should not be deletable while it still has cohorts or creators in it. This stood out as a worthwhile guard, since we never want to orphan creators by removing the waitlist from under them. The check throws a `BusinessException` and returns a 400 if a delete is attempted on a non-empty waitlist.

### Decisions where the spec was silent

Dequeuing more than the total is rejected rather than silently clearing the queue; capacity is gated to 3–50 rather than allowing trivial or huge cohorts; and an empty waitlist is valid rather than an error, so creators can be added later.

### Performance and future change

Modelling creators as counts keeps operations cheap (arithmetic over cohort counts, not per-creator work). The clearest future change is modelling creators as real entities, which would mainly affect the rebalancing logic, where FIFO ordering between individual creators would need to be preserved.

## Time

I went a bit overtime, mainly because I wanted to showcase more of my backend skillset and the organizational effort that goes into structuring and building out a backend system. I always add test cases as I go, since I try to follow TDD as closely as possible (any bug usually means there's a missing test case!). Part of that extra effort was creating minimal Docker files to host the application's infrastructure (UI, backend, and database), along with a focused test suite for the core waiting list service to make sure each method behaves as expected.

---

Thank you again for your time, and consideration.

Sincerely,
Bradley Masciotra
