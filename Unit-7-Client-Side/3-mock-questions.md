# Unit 7: hard mock questions

6 questions, 35 marks, suggested time 105 minutes. These are original questions, harder than the usual paper. Write each answer by hand, then check [4-mock-answers.md](4-mock-answers.md).

## Q1. Strong form validation (5 marks)

Write jQuery validation where the password has at least 8 characters with an uppercase letter, a digit and a symbol; confirm password matches; the phone is a Nepali mobile number (starts with 97 or 98); and errors disappear as the user corrects each field.

---

## Q2. AJAX check for an existing user name (5 marks)

When the user leaves the user name box, check with the server whether the name is taken, without reloading. Write both sides. Why must the server check again on submit?

---

## Q3. Find the bugs (5 marks)

This script never stops an invalid form. Find four faults.

```html
<script>
$("#frm").submit(function () {
  if ($("#phone").value == "") alert("Phone required");
  if (!/\d{10}/.test($("#phone").val())) alert("10 digits");
});
</script>
<script src="jquery.js"></script>
<form id="frm">...</form>
```

---

## Q4. SPA or server-rendered? (5 marks)

Choose for: (a) a news site that depends on Google search (b) a stock trading dashboard (c) an internal admin panel with three forms. Justify, and compare the two in a table.

---

## Q5. React form with a list (5 marks)

Write a React component that adds a student (name required, age 16 to 60) to a list without changing the existing state array. Explain why direct change is wrong.

---

## Q6. Library form with client and server validation (10 marks)

Create an "Issue Book" form: student ID (format `CSIT-` and 3 digits), email, book ID, issue date not in the past, and 1 to 15 days. Validate on the client with jQuery and on the server with annotations. Explain how ASP.NET Core can do the client part without custom script.
