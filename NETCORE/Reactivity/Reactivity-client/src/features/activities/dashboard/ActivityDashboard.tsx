import { Grid } from "semantic-ui-react";
import ActivityList from "./ActivityList";
import { useStore } from "../../../app/stores/store";
import { observer } from "mobx-react-lite";
import { useEffect } from "react";
import LoadingComponent from "../../../app/layout/LoadingComponent";
import ActivityFilter from "./ActivityFilter";

const ActivityDashboard = () => {
  const { activityStore } = useStore();
  const { activityRegistry, loadActivities, initialLoading } = activityStore;

  useEffect(() => {
    if (activityRegistry.size === 0) loadActivities();
  }, [activityRegistry, loadActivities]);

  if (initialLoading) return <LoadingComponent content="Loading app.." />;

  return (
    <Grid>
      <Grid.Column width="10">
        <ActivityList />
      </Grid.Column>
      <Grid.Column width="6">
        <ActivityFilter />
      </Grid.Column>
    </Grid>
  );
};

export default observer(ActivityDashboard);
