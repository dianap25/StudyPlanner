import { useEffect, useState } from 'react';
import { BrowserRouter, Routes, Route, useNavigate } from 'react-router-dom';
import axios from 'axios';

import LoginPage from './pages/auth-view/LoginPage';
import RegisterPage from './pages/auth-view/RegisterPage';
import UsosLoginSuccessPage from './pages/auth-view/UsosLoginSuccessPage';
import SchedulesView from './pages/schedules-view/SchedulesView';
import NewScheduleForm from './pages/schedules-view/NewScheduleForm';
import { RequirementsPage } from "./pages/requirements-view/RequirementsPage";

import './App.css';
import ScheduleDetails from './pages/schedule-detail/ScheduleDetails';
import Navbar from './components/Navbar';
import SettingPage from './pages/settings-view/SettingsPage';
import WelcomePage from './pages/WelcomePage';
import SelectionPage from './pages/auth-view/SelectionPage';
import CoursesView from './pages/courses-view/CoursesView';
import { isJwtValid } from './utils/jwt';
import CourseSelection from './pages/courses-view/CourseSelection';
import AdminPanelPage from './pages/admin-view/AdminPanelPage';
import { ProgClassesPage } from './pages/prog-classes-view.tsx/ProgClassesPage';
import {BrowseRequirementsPage} from './pages/requirements-view/BrowseRequirementsPage';
import {SimilarRequirementsPage} from './pages/requirements-view/SimilarRequirementsPage';

function AppInner() {
  const [isLoggedIn, setIsLoggedIn] = useState(() => {
    const token = localStorage.getItem('token');
    return !!token && isJwtValid(token);
  });

  const navigate = useNavigate();

  useEffect(() => {
    const token = localStorage.getItem('token');
    if (token && !isJwtValid(token)) {
      localStorage.removeItem('token');
    }
  }, []);

  const handleLogin = () => {
    const token = localStorage.getItem('token');
    setIsLoggedIn(!!token && isJwtValid(token));
  };

  const handleLogout = async () => {
    const token = localStorage.getItem('token');

    try {
      if (token) {
        await axios.post(
          'https://localhost:5001/api/auth/logout',
          {},
          { headers: { Authorization: `Bearer ${token}` } },
        );
      }
    } catch (error) {
      console.error('Logout request failed', error);
    } finally {
      localStorage.removeItem('token');
      setIsLoggedIn(false);
      navigate('/login');
    }
  };

  return (
    <>
      <Navbar isLoggedIn={isLoggedIn} onLogout={handleLogout} />

      <Routes>
        <Route path="/" element={<WelcomePage isLoggedIn={isLoggedIn} />} />
        <Route path="/login" element={<LoginPage onLogin={handleLogin} />} />
        <Route path="/register" element={<RegisterPage />} />
        <Route path="/schedules" element={<SchedulesView />} />
        <Route path="/schedules/create" element={<NewScheduleForm />} />
        <Route path="/requirements/:scheduleId" element={<RequirementsPage />} />
        <Route path="/schedules/:id" element={<ScheduleDetails />} />
        <Route path="/schedules/:id/courses" element={<CourseSelection />} />
        <Route path="/courses" element={<CoursesView />} />
        <Route path="/settings" element={<SettingPage />} />
        <Route path="/selection" element={<SelectionPage />} />
        <Route path="/adminpanel" element={<AdminPanelPage />} />
        <Route path="/usos-login-success" element={<UsosLoginSuccessPage onLogin={handleLogin} />} />
        <Route path="/schedules/:scheduleId/classes" element={<ProgClassesPage />} />
        <Route path="/requirements/:scheduleId/browse" element={<BrowseRequirementsPage />} />
        <Route path="/requirements/:scheduleId/similar/:id" element={<SimilarRequirementsPage />} />

      </Routes>
    </>
  );
}

export default function App() {
  return (
    <BrowserRouter>
      <AppInner />
    </BrowserRouter>
  );
}
