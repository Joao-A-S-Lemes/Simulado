import { BrowserRouter, Link, Route, Routes } from "react-router-dom";
import ListarFaturas from "./components/fatura/ListarFaturas";
import CadastrarFatura from "./components/fatura/CadastrarFatura";

function App() {
  return (
    <BrowserRouter>
      <div>
        <nav>
          <ul>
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
        </Routes>
      </div>
    </BrowserRouter>
  );
}

export default App;