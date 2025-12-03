import { BrowserRouter, Routes, Route } from "react-router-dom";
import LoginPage from "./pages/LoginPage";
import RegisterPage from "./pages/RegisterPage";
import SchedulesView from "./pages/schedules-view/SchedulesView";
import NewScheduleForm from "./pages/schedules-view/NewScheduleForm";
import { RequirementsPage } from "./pages/requirements-view/RequirementsPage";
import './App.css';


function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route path="/" element={<LoginPage />} />
        <Route path="/register" element={<RegisterPage />} />
        <Route path="/schedules" element={<SchedulesView />} />
        <Route path="/schedules/create" element={<NewScheduleForm />} />
        <Route path="/requirements/:scheduleId" element={<RequirementsPage />} />
      </Routes>
    </BrowserRouter>
  );
}

export default App;
