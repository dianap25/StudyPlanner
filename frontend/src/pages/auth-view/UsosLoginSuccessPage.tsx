import {useNavigate} from 'react-router-dom';
import { useEffect } from 'react';

export default function UsosLoginSuccessPage()
{
    const navigate = useNavigate();

    useEffect(() => {
    const params = new URLSearchParams(window.location.search);
    const token = params.get("token");

        if (token) {
        localStorage.setItem("token", token);
        }

    navigate("/");
    }, [navigate]);

  return null;

}