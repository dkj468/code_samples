import { Leaf, Brain, Flower, Mail, MapPin, ShieldCheck, ScrollText } from "lucide-react";

const Footer = () => {
  return (
    <footer className="bg-gradient-to-br from-emerald-100 to-green-50 text-gray-700 py-12 px-6 font-sans mt-20">
      <div className="max-w-6xl mx-auto grid grid-cols-1 md:grid-cols-4 gap-10">
        {/* Brand */}
        <div>
          <h2 className="text-2xl font-serif font-bold text-emerald-800 mb-3">Aarogya Basket</h2>
          <p className="text-sm leading-relaxed text-gray-600">
            Embrace holistic healing. Explore natural remedies, balanced living, and time-tested traditions from the
            heart of Ayurveda and beyond.
          </p>
        </div>

        {/* Wellness Links with Icons */}
        <div>
          <h3 className="text-md font-semibold mb-3 text-emerald-700">Explore</h3>
          <ul className="space-y-2 text-sm">
            <li className="flex items-center gap-2 hover:text-emerald-600 transition">
              <Leaf className="w-4 h-4" /> <a href="#">Ayurveda</a>
            </li>
            <li className="flex items-center gap-2 hover:text-emerald-600 transition">
              <Brain className="w-4 h-4" /> <a href="#">Mental Wellness</a>
            </li>
            <li className="flex items-center gap-2 hover:text-emerald-600 transition">
              <Flower className="w-4 h-4" /> <a href="#">Yoga & Balance</a>
            </li>
            <li className="flex items-center gap-2 hover:text-emerald-600 transition">
              <Mail className="w-4 h-4" /> <a href="#">Contact Us</a>
            </li>
          </ul>
        </div>

        {/* Contact Info */}
        <div>
          <h3 className="text-md font-semibold mb-3 text-emerald-700">Contact</h3>
          <p className="flex items-center gap-2 text-sm text-gray-600">
            <Mail className="w-4 h-4" /> contact@aarogyabasket.com
          </p>
          <p className="flex items-center gap-2 text-sm text-gray-600 mt-1">
            <MapPin className="w-4 h-4" /> India
          </p>
        </div>

        {/* Legal */}
        <div>
          <h3 className="text-md font-semibold mb-3 text-emerald-700">Legal</h3>
          <ul className="space-y-2 text-sm">
            <li className="flex items-center gap-2 hover:text-emerald-600 transition">
              <ScrollText className="w-4 h-4" /> <a href="#">Terms of Use</a>
            </li>
            <li className="flex items-center gap-2 hover:text-emerald-600 transition">
              <ShieldCheck className="w-4 h-4" /> <a href="#">Privacy Policy</a>
            </li>
          </ul>
        </div>
      </div>

      {/* Bottom */}
      <div className="text-center text-sm mt-10 border-t pt-4 border-emerald-200 text-gray-500">
        © {new Date().getFullYear()} Aarogya Basket. All rights reserved.
      </div>
    </footer>
  );
};

export default Footer;
