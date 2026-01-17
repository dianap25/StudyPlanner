import {useNavigate} from 'react-router-dom';
import { useEffect } from 'react';

type UsosLoginSuccessPageProps = {
  onLogin: () => void;
};

export default function UsosLoginSuccessPage({ onLogin }: UsosLoginSuccessPageProps)
{
    const navigate = useNavigate();

    useEffect(() => {
    const params = new URLSearchParams(window.location.search);
    const token = params.get("token");

        if (token) {
        localStorage.setItem("token", token);

        }
      onLogin();
    navigate("/");
    }, [navigate]);

  return null;

}