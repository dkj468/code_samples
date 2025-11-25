import { Leaf, Flower, Brain } from "lucide-react";

const Welcome = () => {
  return (
    <section className="flex flex-col items-center justify-center bg-gradient-to-b from-emerald-50 to-green-100 text-gray-800 p-10 rounded-xl border border-green-200 shadow-md font-sans">
      <div className="text-center max-w-3xl">
        <h1 className="text-4xl md:text-5xl font-bold mb-6 text-emerald-800 font-serif">Welcome to Aarogya Basket</h1>
        <p className="text-lg md:text-xl mb-4">Your one-stop solution for all your healthcare needs.</p>
        <p className="text-base md:text-lg mb-6 leading-relaxed">
          At Aarogya Basket, we believe true wellness comes from nature’s bounty and ancient traditions. Explore a
          curated collection of time-tested herbal remedies, nourishing recipes, and lifestyle tips designed to restore
          balance, boost immunity, and support your journey to vibrant health.
        </p>
      </div>

      <div className="flex flex-wrap justify-center gap-4 mt-4">
        <span className="flex items-center gap-2 text-sm md:text-base font-medium text-white bg-emerald-600 px-5 py-2 rounded-full shadow hover:bg-emerald-800 transition">
          <Leaf className="w-4 h-4" /> Ayurveda
        </span>
        <span className="flex items-center gap-2 text-sm md:text-base font-medium text-white bg-pink-500 px-5 py-2 rounded-full shadow hover:bg-pink-800 transition">
          <Flower className="w-4 h-4" /> Yoga & Balance
        </span>
        <span className="flex items-center gap-2 text-sm md:text-base font-medium text-white bg-violet-500 px-5 py-2 rounded-full shadow hover:bg-violet-800 transition">
          <Brain className="w-4 h-4" /> Mental Wellness
        </span>
      </div>
    </section>
  );
};

export default Welcome;
