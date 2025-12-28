# Quizzy Platform (Business Overview)

This document describes Quizzy from a product/business perspective. It is intentionally non-technical so it can be used to generate a customer-facing Word document.

## What Quizzy Is
- A digital platform for teachers to create and deliver quizzes to students.
- Supports lessons/units/subjects so quizzes can be tied to curriculum structure.
- Provides purchase/unlock flows via QR codes for paid content.
- Tracks student progress and performance on quizzes over time.

## Key Actors
- **Teacher**: Creates quizzes, links them to lessons/subjects, assigns questions and answers, reviews results.
- **Student**: Takes quizzes, submits answers, views completion/progress, purchases access when required.
- **Admin**: Manages users/content at a platform level (e.g., superadmin).
- **Point of Sale**: Physical/online locations that issue QR codes to unlock content for students.

## Core Capabilities
- **Quiz Authoring**: Teachers build quizzes, add questions/answers, set time limits, and order questions.
- **Content Linking**: Quizzes can be attached to lessons, units, or subjects for structured delivery.
- **Question Management**: Reusable questions with hints, descriptions, answers, and lesson associations.
- **Student Attempts**: Students submit quiz results; system records answers, correctness, and time spent.
- **Progress Tracking**: Calculates completion status and solved percentage per quiz/student.
- **Purchasing/Unlocking**: QR-code based purchase flow to unlock subject content for students.
- **Notifications**: Supports push targets via user devices (e.g., for OTP or updates).

## Experience Highlights
- Students see only the quizzes they are allowed to access (free or purchased).
- Questions inside a quiz appear in the teacher-defined order.
- A quiz shows linked context (lesson/unit/subject), time expiration, purchased status, and student progress.
- Each question returns its possible answers; student responses are validated against quiz membership.

## Typical Flows
- **Teacher creates a quiz**: Selects entities (lesson/unit/subject), enters duration, adds/chooses questions, sets order, and publishes.
- **Student takes a quiz**: Opens available quiz, answers ordered questions, submits; platform stores answers and computes results.
- **Purchase via QR**: Student scans/enters QR code from a point of sale to unlock subject-linked quizzes.
- **Progress view**: Student sees solved percentage, time spent, and completion status per quiz.

## Data Points Visible to the Frontend
- Quiz: id, teacher, linked lessons/units/subjects, time expiration, question list (ordered), purchase flag, student progress.
- Question: id, title, hint/description, ordered position, answers (with correctness flag hidden from students), lesson names.
- Submission: student’s selected answers, time spent per question, and computed results (solved count/percentage, completion).
- User: name, email/phone (with country calling code), and role (student/teacher/admin).

## Business Value
- Speeds up quiz creation and delivery for teachers.
- Gives students structured, curriculum-aligned practice with clear progress indicators.
- Enables monetization through controlled access (QR purchases) while keeping content organized by subject.
