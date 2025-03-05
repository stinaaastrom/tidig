FROM debian:bookworm

ARG DOTNET_VERSION=9.0
ARG NODE_VERSION=23

RUN apt update \
    && apt install -y \
    curl \
    git \
    unzip \
    bash-completion \
    sudo

RUN curl -fsSL https://deb.nodesource.com/setup_${NODE_VERSION}.x | bash - && \
    apt-get install -y nodejs

RUN curl -o packages-microsoft-prod.deb https://packages.microsoft.com/config/debian/12/packages-microsoft-prod.deb  \
    && sudo dpkg -i packages-microsoft-prod.deb \
    && rm packages-microsoft-prod.deb \
    && apt update \
    && apt install -y dotnet-sdk-${DOTNET_VERSION}

# install sqlcmd and add to bashrc
RUN dotnet tool install --global dotnet-ef
# easy way to run migrations? local db => everyone has to run them

RUN curl -sS https://starship.rs/install.sh | sh -s -- --yes \
	&& echo 'eval "$(starship init bash)"' >> ~/.bashrc
RUN mkdir -p ~/.config && cat <<EOF > ~/.config/starship.toml
add_newline=false
[directory]
truncate_to_repo = true
[character]
error_symbol = "[✗](bold red)"
[container]
disabled = true
[username]
disabled = true
EOF