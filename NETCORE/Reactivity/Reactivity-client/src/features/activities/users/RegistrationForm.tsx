import { ErrorMessage, Form, Formik } from "formik";
import { observer } from "mobx-react-lite";
import MyTextInput from "../../../app/common/form/MyTextInput";
import { Button, Header, Label } from "semantic-ui-react";
import * as Yup from "yup";
import { useStore } from "../../../app/stores/store";
import ValidationError from "../../errors/ValidationError";

const RegistrationForm = () => {
  const { identityStore } = useStore();
  const validationSchema = Yup.object({
    email: Yup.string().required(),
    displayName: Yup.string().required(),
    userName: Yup.string().required(),
    password: Yup.string().required(),
  });
  return (
    <Formik
      initialValues={{
        displayName: "",
        email: "",
        password: "",
        userName: "",
        error: "",
      }}
      onSubmit={async (values, { setErrors }) =>
        await identityStore.register(values).catch((err) => {
          // console.log(err);
          setErrors({ error: err });
        })
      }
      validationSchema={validationSchema}
      enableReinitialize
    >
      {({ handleSubmit, isSubmitting, isValid, dirty, errors }) => {
        return (
          <Form
            className="ui form error"
            onSubmit={handleSubmit}
            autoComplete="false"
          >
            <Header as="h2" content="Register" color="teal" />
            <MyTextInput name="email" placeholder="Email" />
            <MyTextInput name="displayName" placeholder="Display Name" />
            <MyTextInput name="userName" placeholder="User Name" />
            <MyTextInput
              name="password"
              placeholder="Password"
              type="password"
            />
            <ErrorMessage
              name="error"
              render={() => (
                <ValidationError errors={errors.error as unknown as string[]} />
              )}
            />
            <Button
              type="submit"
              content="Register"
              positive
              fluid
              loading={isSubmitting}
              disabled={!dirty || !isValid}
            />
          </Form>
        );
      }}
    </Formik>
  );
};

export default observer(RegistrationForm);
