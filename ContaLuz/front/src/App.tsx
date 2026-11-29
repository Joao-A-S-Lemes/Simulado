import { BrowserRouter, Link, Route, Routes } from "react-router-dom";
import ListarFaturas from "./components/fatura/ListarFaturas";
import CadastrarFatura from "./components/fatura/CadastrarFatura";
import ListarConsumidores from "./components/consumidor/ListarConsumidores";
import CadastrarConsumidor from "./components/consumidor/CadastrarConsumidor";
import AlterarConsumidor from "./components/consumidor/AlterarConsumidor";

function App() {
  return (
    <BrowserRouter>
      <div>
        <nav>
          <ul>
            <li>
              <Link to="/consumidores">Consumidores</Link>
            </li>
            <li>
              <Link to="/consumidor/cadastrar">Cadastrar Consumidor</Link>
            </li>
            <li>
              <Link to="/">Lista de Faturas</Link>
            </li>
            <li>
              <Link to="/fatura/cadastrar">Cadastrar Fatura</Link>
            </li>
          </ul>
        </nav>
        <Routes>
          <Route path="/" element={<ListarFaturas />} />
          <Route path="/fatura/cadastrar" element={<CadastrarFatura />} />
          <Route path="/consumidores" element={<ListarConsumidores />} />
          <Route path="/consumidor/cadastrar" element={<CadastrarConsumidor />} />
          <Route path="/consumidor/alterar/:cpf" element={<AlterarConsumidor />} />
        </Routes>
      </div>
    </BrowserRouter>
  );
}

export default App;