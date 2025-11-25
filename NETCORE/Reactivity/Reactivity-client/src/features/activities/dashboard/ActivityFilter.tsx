import Calendar from "react-calendar";
import { Header, Menu } from "semantic-ui-react";

const ActivityFilter = () => {
  return (
    <>
      <Menu vertical style={{ width: "100%", marginTop: 28 }}>
        <Header attached icon="filter" content="Filters" color="teal" />
        <Menu.Item content="All Activities" />
        <Menu.Item content="I'm going" />
        <Menu.Item content="I'm hosting" />
      </Menu>
      <Header />
      <Calendar />
    </>
  );
};

export default ActivityFilter;
