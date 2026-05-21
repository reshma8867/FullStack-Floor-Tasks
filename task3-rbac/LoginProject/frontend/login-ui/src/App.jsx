import {BrowserRouter,Routes,Route} from "react-router-dom";
import Login from "./pages/Login";
import Dashboard from "./pages/Dashboard";
import Admin from "./pages/Admin";
import Manager from "./pages/Manager";
import User from "./pages/User";

function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route
          path="/"
          element={<Login />}
        />

        <Route
          path="/dashboard"
          element={<Dashboard />}
        />

        <Route
          path="/admin"
          element={<Admin />}
        />

        <Route
          path="/manager"
          element={<Manager />}
        />

        <Route
          path="/user"
          element={<User />}
        />
        
      </Routes>
    </BrowserRouter>
  );
}

export default App;