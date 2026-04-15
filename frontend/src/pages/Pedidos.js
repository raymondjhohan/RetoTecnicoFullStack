
import { useEffect, useState } from "react";
import axios from "axios";

export default function Pedidos() {
  const [data, setData] = useState([]);

  useEffect(() => {
    axios.get("http://localhost:5000/api/pedidos", {
      headers: { Authorization: "Bearer " + localStorage.getItem("token") }
    }).then(res => setData(res.data));
  }, []);

  return (
    <ul>
      {data.map(p => <li key={p.id}>{p.numeroPedido}</li>)}
    </ul>
  );
}
