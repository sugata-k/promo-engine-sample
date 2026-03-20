# promo-engine-sample
Code snippets created for demonstration purpose

# Valid Use Case
- Multiple Orders received
- Each order has promo codes

# After processing
- Valid promos applied
- Promos marked as consumed
- Failed ones reported
- Failed ones are raised as events for asynchronous processing using SQS -> lambda

## Main Area of focus:
- Program.cs
    - Custom APIClient created with resilency pattern for microservices architecture
    - Custom middleware injected

- PromoService.cs
    - IIdempotencyService is used for performance increment and idempotent behavior
    - Failed items are sent as events for eventual consistency

- PromoRepository.cs
    - Basic concurrency behavior achieve by implementing thread limiting

- CustomSourceMiddleware.cs
    - Custom middleware created, to add custom header in the request body from map