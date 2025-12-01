import { BrowserRouter, Routes, Route } from 'react-router-dom';
import LoginPage from './pages/LoginPage';
import RegisterPage from './pages/RegisterPage';
import SchedulesView from './pages/schedules-view/SchedulesView';
import NewScheduleForm from './pages/schedules-view/NewScheduleForm';
import './App.css';
import ScheduleDetails from './pages/schedule-detail/ScheduleDetails';
import Navbar from './components/Navbar';

function App() {
  return (
    <BrowserRouter>
      <Navbar />
      <Routes>
        <Route path="/" element={<LoginPage />} />
        <Route path="/register" element={<RegisterPage />} />
        <Route path="/schedules" element={<SchedulesView />} />
        <Route path="/schedules/create" element={<NewScheduleForm />} />
        <Route path="/schedules/:id" element={<ScheduleDetails />} />
      </Routes>
    </BrowserRouter>
  );
}

export default App;
