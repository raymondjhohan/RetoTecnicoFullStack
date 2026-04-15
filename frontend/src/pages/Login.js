
import axios from "axios";

export default function Login() {
  const login = async () => {
    const res = await axios.post("http://localhost:5000/auth/login", {
      email: "admin@test.com",
      password: "123456"
    });
    localStorage.setItem("token", res.data.token);
    window.location.href = "/pedidos";
  };

  return <button onClick={login}>Login</button>;
}
