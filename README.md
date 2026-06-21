<img width="769" height="511" alt="image" src="https://github.com/user-attachments/assets/ce7640c7-5dd6-4cf7-b76f-c15b8afdcff3" />

 Rent Tech Cloud Adapted System

A Cloud-Adapted Equipment Rental Management System featuring a dynamic billing engine. Built with C# and architected for scalable deployment on AWS infrastructure.

  Architecture & AWS Integration Strategy
This monolithic application is designed with cloud migration in mind. The architecture prepares for a decoupled deployment using the following AWS services:
* **Database Migration:** The SQL Server schema is optimized for deployment on **Amazon RDS** (Relational Database Service) for automated backups and Multi-AZ high availability.
* **Compute & Scaling:** The core Billing Engine and business logic are structured to run on **Amazon EC2** instances, placed behind an **Application Load Balancer (ELB)** with **Auto Scaling Groups** (Horizontal Scaling) to handle peak rental seasons.
* **Monitoring:** Prepared for integration with **Amazon CloudWatch** to track system health checks and custom billing metrics.
* **Content Delivery:** Static assets and frontend delivery optimized for **Amazon CloudFront (CDN)**.

##  Core Features
* **Dynamic Pricing Engine:** Calculates complex rental rates based on condition, model year, and demand tiers (PURI, AURI, NURI).
* **Smart Billing:** Uber-like dynamic billing calculations integrated smoothly with the database.
* **Database Integration:** Secure, injection-safe SQL architecture utilizing `SqlParameter`.

##  Tech Stack
* **Cloud Platform:** AWS Architecture (Target Deployment)
* **Language:** C# (.NET)
* **Database:** Microsoft SQL Server (Prepared for Amazon RDS)
