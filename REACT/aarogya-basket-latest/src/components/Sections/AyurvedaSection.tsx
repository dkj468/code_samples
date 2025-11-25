import { Leaf } from "lucide-react";
import { Link } from "react-router-dom"; // or use <a> if not using React Router

const ayurvedaTopics = [
  {
    title: "Herbal Remedies",
    description: "Harness nature with turmeric, ashwagandha, tulsi & neem for healing.",
  },
  {
    title: "Dosha Balancing",
    description: "Identify your mind-body type and live in rhythm with it.",
  },
  {
    title: "Seasonal Routines",
    description: "Ayurvedic dinacharya to keep you balanced through the year.",
  },
  {
    title: "Ayurvedic Diet",
    description: "Eat mindfully with sattvic meals tailored to your dosha.",
  },
  {
    title: "Panchakarma Therapy",
    description: "Deep detox and rejuvenation through traditional therapies.",
  },
  {
    title: "Rasayana",
    description: "Boost longevity and vitality with restorative herbal tonics.",
  },
];

const AyurvedaSection = () => {
  return (
    <section className="flex justify-center py-10 px-4 bg-emerald-50">
      <div className="max-w-6xl w-full bg-white rounded-2xl shadow-lg p-8 border border-emerald-100">
        {/* Header */}
        <div className="text-center text-emerald-900 mb-8">
          <div className="inline-flex items-center gap-2 mb-4 text-emerald-700">
            <Leaf className="w-6 h-6" />
            <h2 className="text-3xl font-bold font-serif">Ayurveda</h2>
          </div>
          <p className="text-lg leading-relaxed font-sans">
            Ayurveda, the science of life, uses natural herbs, routines, and mindful living to harmonize the body, mind,
            and spirit with nature.
          </p>
        </div>

        {/* Cards */}
        <div className="grid gap-6 sm:grid-cols-1 md:grid-cols-2 lg:grid-cols-3 mb-6">
          {ayurvedaTopics.map((item, idx) => (
            <div key={idx} className="bg-emerald-100 rounded-xl p-5 shadow hover:shadow-emerald-900 transition">
              <h3 className="text-lg font-semibold mb-2">{item.title}</h3>
              <p className="text-sm text-emerald-800">{item.description}</p>
            </div>
          ))}
        </div>

        {/* Read More Button */}
        <div className="flex justify-center">
          <Link
            to="/ayurveda" // or use <a href="/ayurveda"> if not using React Router
            className="bg-emerald-600 text-white px-6 py-2 rounded-full shadow hover:bg-emerald-700 transition text-sm font-medium"
          >
            Read More
          </Link>
        </div>
      </div>
    </section>
  );
};

export default AyurvedaSection;
