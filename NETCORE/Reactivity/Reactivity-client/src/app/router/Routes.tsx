import { RouteObject, createBrowserRouter } from "react-router-dom";
import App from "../layout/App";
import ActivityDashboard from "../../features/activities/dashboard/ActivityDashboard";
import ActivityDetail from "../../features/activities/details/ActivityDetail";
import ActivityForm from "../../features/activities/forms/ActivityForm";
import TestErrors from "../../features/errors/TestError";
import NotFound from "../../features/errors/NotFound";
import ServerError from "../../features/errors/ServerError";
import LoginForm from "../../features/activities/users/LoginForm";

const routes: RouteObject[] = [
  {
    path: "/",
    element: <App />,
    children: [
      {
        path: "",
        element: <ActivityDashboard />,
      },
      {
        path: "activities",
        element: <ActivityDashboard />,
      },
      {
        path: "activity/:id",
        element: <ActivityDetail />,
      },
      {
        path: "activity/create",
        element: <ActivityForm />,
      },
      {
        path: "login",
        element: <LoginForm />,
      },
      {
        path: "activity/manage/:id",
        element: <ActivityForm />,
      },
      {
        path: "errors",
        element: <TestErrors />,
      },
      {
        path: "not-found",
        element: <NotFound />,
      },
      {
        path: "*",
        element: <NotFound />,
      },
      {
        path: "server-error",
        element: <ServerError />,
      },
    ],
  },
];

export const router = createBrowserRouter(routes);
