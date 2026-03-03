# 🎓 Apex University - Event Management System

A premium, modern, and responsive Event Management System built for Apex University students and administrators. This application allows students to browse upcoming campus events, register for them, and provide feedback, while administrators can manage the entire event lifecycle.

---

## ✨ Key Features

### 👤 Student Features
- **Modern Event Feed**: Browse all upcoming university events with a sleek, card-based interface.
- **Event Registration (RSVP)**: Register for events with instant feedback.
- **My Registrations**: Track and manage your upcoming event attendance.
- **Feedback System**: Share your experience by providing star ratings and detailed reviews.
- **Responsive Design**: Fully optimized for mobile, tablet, and desktop viewing.

### 🛡️ Administrative Features
- **Secure Admin Dashboard**: Restricted access for university staff.
- **Event Management**: Full CRUD operations (Create, Read, Update, Delete) for events.
- **RSVP Tracking**: Monitor registration numbers for planning purposes.
- **Feedback Moderation**: View student reviews to improve campus events.

---

## 🚀 Tech Stack

- **Frontend**: [Blazor WebAssembly (WASM)](https://dotnet.microsoft.com/en-us/apps/aspnet/web-apps/blazor) - For a fast, interactive single-page application experience using C#.
- **Backend-as-a-Service**: [Firebase](https://firebase.google.com/)
  - **Firestore**: Real-time NoSQL database for events, RSVPs, and feedback.
  - **Authentication**: Secure email/password login.
- **Styling**: [Bootstrap 5](https://getbootstrap.com/) & Custom CSS - Featuring glassmorphism, smooth animations, and the "Outfit" typography.
- **Icons**: [Bootstrap Icons](https://icons.getbootstrap.com/).

---

## 🛠️ Getting Started

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- A modern web browser (Edge, Chrome, Firefox)

### Installation & Run
1. **Clone the repository**:
   ```bash
   git clone https://github.com/your-username/apex-university.git
   cd apex-university
   ```

2. **Navigate to the project directory**:
   ```bash
   cd Apex/ApexUni/ApexUniversity
   ```

3. **Run the application**:
   ```bash
   dotnet watch run
   ```
   The application will automatically open in your default browser at `https://localhost:5001` (or a similar port).

---

## 📁 Project Structure

- `Pages/`: Contains the core `.razor` components for the UI (Home, EventDetails, AdminDashboard, etc.).
- `Layout/`: Main navigation and site structure components.
- `Models/`: Data structures representing Events, Users, and Feedback.
- `wwwroot/`: Static assets including CSS, images, and the `index.html` entry point (which contains the Firebase configuration).
- `_Imports.razor`: Shared namespaces used across the Razor components.

---

## 🔐 Configuration

The application is currently configured with a Firebase project. If you wish to use your own:
1. Create a project at the [Firebase Console](https://console.firebase.google.com/).
2. Enable **Firestore**, **Authentication**, and **Storage**.
3. Update the `firebaseConfig` object in [index.html](file:///c:/Users/USER/Desktop/Apex/Apex%20University/Apex/ApexUni/ApexUniversity/wwwroot/index.html) with your project's credentials.

---

## 📄 License
This project is developed for educational purposes at Apex University.
