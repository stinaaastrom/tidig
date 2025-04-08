<div class="flex h-full items-center justify-center">
	<form action="?/login" method="POST" class="bg-base-200 flex flex-col gap-3 rounded-md p-5">
		<div>
			<label for="liuid">Liuid: </label>
			<input name="liuid" type="text" class="bg-base-100" />
		</div>

		<select name="role">
			<option value="user">Användare</option>
			<option value="admin">Administratör</option>
		</select>
		<button class="btn btn-primary">Login</button>
	</form>
</div>
