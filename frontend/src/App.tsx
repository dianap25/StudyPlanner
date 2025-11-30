
import { BrowserRouter, Routes, Route } from "react-router-dom";
import LoginPage from "./pages/auth-view/LoginPage";
import RegisterPage from "./pages/auth-view/RegisterPage";
import SchedulesView from "./pages/schedules-view/SchedulesView";
import NewScheduleForm from "./pages/schedules-view/NewScheduleForm";
import HomePage from "./pages/HomePage";
import WelcomePage from "./pages/WelcomePage";
import SettingPage from "./pages/settings-view/SettingsPage";
import './App.css';
import ScheduleDetails from './pages/schedule-detail/ScheduleDetails';
import Navbar from './components/Navbar';


function App() {
  return (
    <BrowserRouter>
      <Navbar />
      <Routes>
        <Route path="/" element={<WelcomePage />} />
        <Route path="/login" element={<LoginPage />} />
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
