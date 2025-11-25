import { BrowserRouter, Routes, Route } from "react-router-dom";
import LoginPage from "./pages/auth-view/LoginPage";
import RegisterPage from "./pages/auth-view/RegisterPage";
import SchedulesView from "./pages/schedules-view/SchedulesView";
import NewScheduleForm from "./pages/schedules-view/NewScheduleForm";
<<<<<<< HEAD
import HomePage from "./pages/HomePage";
import WelcomePage from "./pages/WelcomePage";
import SettingPage from "./pages/settings-view/SettingsPage";
=======
import "./App.css";
import ScheduleDetails from "./pages/schedule-detail/ScheduleDetails";
>>>>>>> b868eed (added a page for viewing individual schedule)

function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route path="/" element={<WelcomePage />} />
        <Route path="/login" element={<LoginPage />} />
        <Route path="/register" element={<RegisterPage />} />
        <Route path="/home" element={<HomePage />} />
        <Route path="/schedules" element={<SchedulesView />} />
        <Route path="/schedules/create" element={<NewScheduleForm />} />
<<<<<<< HEAD
        <Route path="/settings" element={<SettingPage />} />
=======
        <Route path="/schedules/:id" element={<ScheduleDetails />} />
>>>>>>> b868eed (added a page for viewing individual schedule)
      </Routes>
    </BrowserRouter>
  );
}

export default App;
