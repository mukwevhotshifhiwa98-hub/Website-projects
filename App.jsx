import { BrowserRouter, Routes, Route } from "react-router-dom";
import Home from "./pages/Home";
import CasePage from "./pages/CasePage";
import SuspectsPage from "./pages/SuspectsPage";
import EvidencePage from "./pages/EvidencePage";
import InvestigationPage from "./pages/InvestigationPage";
import DashboardPage from "./pages/DashboardPage";

export default function App() {
    return (
        <BrowserRouter>
            <main className="container">
                <Routes>
                    <Route path="/" element={<Home />} />
                    <Route path="/case" element={<CasePage />} />
                    <Route path="/suspects" element={<SuspectsPage />} />
                    <Route path="/evidence" element={<EvidencePage />} />
                    <Route path="/investigation" element={<InvestigationPage />} />
                    <Route path="/dashboard" element={<DashboardPage />} />
                </Routes>
            </main>
        </BrowserRouter>
    );
}