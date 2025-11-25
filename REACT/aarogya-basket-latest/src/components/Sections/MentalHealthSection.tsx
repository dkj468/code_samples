import { Brain } from "lucide-react";
import { Link } from "react-router-dom";

const mentalHealthTopics = [
  {
    title: "Mindfulness",
    description: "Stay rooted in the present and reduce anxiety through awareness.",
  },
  {
    title: "Stress Relief",
    description: "Daily techniques to manage work-life balance and emotional load.",
  },
  {
    title: "Sleep Hygiene",
    description: "Tips to enhance sleep quality and circadian alignment.",
  },
  {
    title: "Journaling",
    description: "Track emotions and gain insights into mental patterns.",
  },
  {
    title: "Therapeutic Herbs",
    description: "Natural aids like brahmi and jatamansi for mental clarity.",
  },
  {
    title: "Breathwork",
    description: "Control your nervous system with calming breath practices.",
  },
];

const MentalHealthSection = () => {
  return (
    <section className="flex justify-center py-10 px-4 bg-violet-50">
      <div className="max-w-6xl w-full bg-white rounded-2xl shadow-lg p-8 border border-violet-100">
        {/* Header */}
        <div className="text-center text-violet-900 mb-8">
          <div className="inline-flex items-center gap-2 mb-4 text-violet-700">
            <Brain className="w-6 h-6" />
            <h2 className="text-3xl font-bold font-serif">Mental Wellness</h2>
          </div>
          <p className="text-lg leading-relaxed font-sans">
            Mental wellness is the foundation of a vibrant life. Learn to calm the mind, manage stress, and build
            resilience naturally.
          </p>
        </div>

        {/* Cards */}
        <div className="grid gap-6 sm:grid-cols-1 md:grid-cols-2 lg:grid-cols-3 mb-6">
          {mentalHealthTopics.map((item, idx) => (
            <div key={idx} className="bg-violet-100 rounded-xl p-5 shadow hover:shadow-md transition">
              <h3 className="text-lg font-semibold mb-2">{item.title}</h3>
              <p className="text-sm text-violet-800">{item.description}</p>
            </div>
          ))}
        </div>

        {/* Read More */}
        <div className="flex justify-center">
          <Link
            to="/mental-health"
            className="bg-violet-600 text-white px-6 py-2 rounded-full shadow hover:bg-violet-700 transition text-sm font-medium"
          >
            Read More
          </Link>
        </div>
      </div>
    </section>
  );
};

export default MentalHealthSection;
