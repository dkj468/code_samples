import Footer from "./components/Layout/Footer";
import Nav from "./components/Layout/Nav";
import Welcome from "./components/Layout/Welcome";
import AyurvedaSection from "./components/Sections/AyurvedaSection";
import MentalHealthSection from "./components/Sections/MentalHealthSection";
import YogaSection from "./components/Sections/YogaSection";

function App() {
  return (
    <main>
      <Nav />
      <Welcome />
      <AyurvedaSection />
      <YogaSection />
      <MentalHealthSection />
      <Footer />
    </main>
  );
}

export default App;
