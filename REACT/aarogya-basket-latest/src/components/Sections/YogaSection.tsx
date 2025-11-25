import { HeartPulse } from "lucide-react";
import { Link } from "react-router-dom"; // or <a href="...">

const yogaTopics = [
  {
    title: "Asanas",
    description: "Improve flexibility, strength, and posture through mindful movement.",
  },
  {
    title: "Pranayama",
    description: "Harness the power of breath for inner calm and energy control.",
  },
  {
    title: "Meditation",
    description: "Cultivate awareness, clarity, and emotional balance.",
  },
  {
    title: "Surya Namaskar",
    description: "A dynamic sequence to energize the body and mind.",
  },
  {
    title: "Chakra Healing",
    description: "Balance energy centers through poses and breath.",
  },
  {
    title: "Yoga Nidra",
    description: "Experience deep relaxation and mental rejuvenation.",
  },
];

const YogaSection = () => {
  return (
    <section className="flex justify-center py-10 px-4 bg-pink-50">
      <div className="max-w-6xl w-full bg-white rounded-2xl shadow-lg p-8 border border-pink-100">
        {/* Header */}
        <div className="text-center text-pink-900 mb-8">
          <div className="inline-flex items-center gap-2 mb-4 text-pink-700">
            <HeartPulse className="w-6 h-6" />
            <h2 className="text-3xl font-bold font-serif">Yoga & Balance</h2>
          </div>
          <p className="text-lg leading-relaxed font-sans">
            Yoga unites body, mind, and spirit. Discover practices that cultivate awareness, inner peace, and holistic
            strength.
          </p>
        </div>

        {/* Cards */}
        <div className="grid gap-6 sm:grid-cols-1 md:grid-cols-2 lg:grid-cols-3 mb-6">
          {yogaTopics.map((item, idx) => (
            <div key={idx} className="bg-pink-100 rounded-xl p-5 shadow hover:shadow-md transition">
              <h3 className="text-lg font-semibold mb-2">{item.title}</h3>
              <p className="text-sm text-pink-800">{item.description}</p>
            </div>
          ))}
        </div>

        {/* Read More */}
        <div className="flex justify-center">
          <Link
            to="/yoga"
            className="bg-pink-600 text-white px-6 py-2 rounded-full shadow hover:bg-pink-700 transition text-sm font-medium"
          >
            Read More
          </Link>
        </div>
      </div>
    </section>
  );
};

export default YogaSection;
