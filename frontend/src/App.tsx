import { useState } from "react";
import { BrowserRouter, Routes, Route } from "react-router-dom";
import LoginPage from "./pages/auth-view/LoginPage";
import RegisterPage from "./pages/auth-view/RegisterPage";
import SchedulesView from "./pages/schedules-view/SchedulesView";
import NewScheduleForm from "./pages/schedules-view/NewScheduleForm";
import './App.css';
import ScheduleDetails from "./pages/schedule-detail/ScheduleDetails";
import Navbar from "./components/Navbar";
import SettingPage from "./pages/settings-view/SettingsPage";
import WelcomePage from "./pages/WelcomePage";


function App() {
  const [isLoggedIn, setIsLoggedIn] = useState(
    () => !!localStorage.getItem("token")
  );

  const handleLogin = () => {
    setIsLoggedIn(true);
  };

  const handleLogout = () => {
    localStorage.removeItem("token");
    setIsLoggedIn(false);
  };

  return (
    <BrowserRouter>
      <Navbar isLoggedIn={isLoggedIn} onLogout={handleLogout} />

      <Routes>
<<<<<<< HEAD
        <Route path="/" element={<WelcomePage />} />
        <Route path="/login" element={<LoginPage />} />
=======
        <Route path="/" element={<WelcomePage isLoggedIn={isLoggedIn} />} />
        <Route path="/login" element={<LoginPage onLogin={handleLogin} />} />
>>>>>>> 2449593 (Corrected conflicts)
        <Route path="/register" element={<RegisterPage />} />
        <Route path="/home" element={<HomePage />} />
        <Route path="/schedules" element={<SchedulesView />} />
        <Route path="/schedules/create" element={<NewScheduleForm />} />
        <Route path="/settings" element={<SettingPage />} />
        <Route path="/schedules/:id" element={<ScheduleDetails />} />
        <Route path="/settings" element={<SettingPage />} />
      </Routes>
    </BrowserRouter>
  );
}

export default App;
