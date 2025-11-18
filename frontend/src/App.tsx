import { BrowserRouter, Routes, Route } from "react-router-dom";
import LoginPage from "./pages/LoginPage";
import RegisterPage from "./pages/RegisterPage";
import SchedulesView from "./pages/schedules-view/SchedulesView";

function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route path="/" element={<LoginPage />} />
        <Route path="/register" element={<RegisterPage />} />
        <Route path="/schedules" element={<SchedulesView />} />
      </Routes>
    </BrowserRouter>
  );
}

export default App;
